import { useCallback, useEffect, useState, type FormEvent, type ReactNode } from 'react'
import { BrowserRouter, Link, Navigate, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { ArrowRight, BookOpen, House, LogOut, MessageCircle, UserRound, Users } from 'lucide-react'
import { apiRequest, clearSession, getApiBaseUrl, getSession, saveSession, type AuthSession } from './auth'
import { queueAttendance, syncPendingAttendance, type OfflineAttendanceItem } from './offlineAttendance'
import { ReactionModal } from './ReactionModal'
import type { ReactionParticipant } from './reactionInteractions'
import { AdminAreaPage } from './AdminArea'
import { getPostLoginRoute } from './roleAccess'

const navItems = [
  { path: '/inicio-aluno', label: 'Início', icon: House },
  { path: '/licao-da-semana', label: 'Lições', icon: BookOpen },
  { path: '/mural-da-turma', label: 'Turma', icon: Users },
  { path: '/perfil-e-loja', label: 'Perfil', icon: UserRound }
]

type BeforeInstallPromptEvent = Event & {
  prompt: () => Promise<void>
  userChoice: Promise<{ outcome: 'accepted' | 'dismissed'; platform: string }>
}

function InstallPwaButton() {
  const [promptEvent, setPromptEvent] = useState<BeforeInstallPromptEvent | null>(null)
  const [showIosHint, setShowIosHint] = useState(false)

  useEffect(() => {
    const standalone = window.matchMedia('(display-mode: standalone)').matches
      || ('standalone' in window.navigator && (window.navigator as Navigator & { standalone?: boolean }).standalone)
    if (standalone) return
    const isIos = /iphone|ipad|ipod/i.test(window.navigator.userAgent)
    setShowIosHint(isIos)
    const handlePrompt = (event: Event) => {
      event.preventDefault()
      setPromptEvent(event as BeforeInstallPromptEvent)
    }
    window.addEventListener('beforeinstallprompt', handlePrompt)
    return () => window.removeEventListener('beforeinstallprompt', handlePrompt)
  }, [])

  async function install() {
    if (!promptEvent) return
    await promptEvent.prompt()
    await promptEvent.userChoice
    setPromptEvent(null)
  }

  if (!promptEvent && !showIosHint) return null
  return (
    <div className="mt-4 rounded-lg border border-indigo-100 bg-indigo-50 p-3 text-sm">
      {promptEvent ? (
        <button type="button" onClick={() => void install()} className="h-11 w-full rounded-md bg-indigo-700 px-4 font-semibold text-white">
          Instalar aplicativo
        </button>
      ) : (
        <p>Para instalar no iPhone/iPad, toque em <strong>Compartilhar</strong> e escolha <strong>Adicionar à Tela de Início</strong>.</p>
      )}
    </div>
  )
}

function BottomNavigation() {
  const location = useLocation()

  return (
    <nav className="fixed bottom-0 left-0 right-0 z-40 mx-auto max-w-md border-t border-slate-200 bg-white/95 px-2 pb-[max(8px,env(safe-area-inset-bottom))] pt-2 backdrop-blur">
      <div className="grid grid-cols-4">
        {navItems.map(({ path, label, icon: Icon }) => {
          const active = location.pathname === path
          return (
            <Link key={path} to={path} className={`flex min-h-14 flex-col items-center justify-center gap-1 text-xs ${active ? 'text-indigo-700' : 'text-slate-500'}`}>
              <Icon size={20} strokeWidth={active ? 2.5 : 2} />
              <span>{label}</span>
            </Link>
          )
        })}
      </div>
    </nav>
  )
}

function PageShell({ title, eyebrow, children }: { title: string; eyebrow?: string; children: ReactNode }) {
  const session = getSession()

  async function logout() {
    try {
      if (session) await apiRequest('/api/v1/auth/logout', { method: 'POST', body: JSON.stringify({ refreshToken: session.refreshToken }) })
    } catch {
      // A sessão local é limpa mesmo quando o servidor estiver indisponível.
    } finally {
      clearSession()
      window.location.assign('/ebd-conecta/login')
    }
  }
  return (
    <main className="mx-auto min-h-dvh max-w-md bg-slate-50 px-4 pb-24 pt-6 text-slate-900">
      <div className="flex items-start justify-between gap-3">
        <div>
          {eyebrow && <p className="mb-1 text-sm font-semibold text-indigo-700">{eyebrow}</p>}
          <h1 className="text-2xl font-bold tracking-normal">{title}</h1>
        </div>
        {session && (
          <button type="button" onClick={logout} className="inline-flex min-h-10 items-center gap-1.5 rounded-md border border-slate-200 bg-white px-3 text-sm font-semibold text-slate-600" aria-label="Sair da conta">
            <LogOut size={16} /> Sair
          </button>
        )}
      </div>
      <div className="mt-5">{children}</div>
    </main>
  )
}

function ConnectionPage() {
  const navigate = useNavigate()
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [displayName, setDisplayName] = useState('')
  const [inviteCode, setInviteCode] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  async function submit(event: FormEvent) {
    event.preventDefault()
    setError('')
    setLoading(true)

    try {
      const path = mode === 'login' ? '/api/v1/auth/login' : '/api/v1/auth/register'
      const body = mode === 'login'
        ? { email, password }
        : { displayName, email, password, churchInviteCode: inviteCode, role: 'Student' }
      const session = await apiRequest<AuthSession>(path, { method: 'POST', body: JSON.stringify(body) })
      saveSession(session)
      navigate(getPostLoginRoute(session.user.memberships[0]?.role), { replace: true })
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : 'Não foi possível entrar.')
    } finally {
      setLoading(false)
    }
  }
  return (
    <main className="mx-auto flex min-h-dvh max-w-md flex-col justify-between bg-white px-5 py-8 text-slate-900">
      <header className="pt-4 text-center">
        <div className="mx-auto flex h-24 w-24 items-center justify-center rounded-2xl border border-indigo-100 bg-indigo-50">
          <BookOpen size={44} className="text-indigo-700" />
        </div>
        <p className="mt-4 text-sm font-bold text-indigo-700">EBD Conecta</p>
        <h1 className="mt-2 text-3xl font-bold">Conecte-se à sua Escola Bíblica</h1>
        <p className="mt-3 text-sm text-slate-500">Digite o código da sua igreja para acessar sua turma.</p>
      </header>

      <form onSubmit={submit} className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <div className="mb-4 grid grid-cols-2 rounded-md bg-slate-100 p-1">
          <button type="button" onClick={() => setMode('login')} className={`min-h-10 rounded-md text-sm font-semibold ${mode === 'login' ? 'bg-white text-indigo-700 shadow-sm' : 'text-slate-500'}`}>Entrar</button>
          <button type="button" onClick={() => setMode('register')} className={`min-h-10 rounded-md text-sm font-semibold ${mode === 'register' ? 'bg-white text-indigo-700 shadow-sm' : 'text-slate-500'}`}>Criar conta</button>
        </div>

        {mode === 'register' && (
          <>
            <label className="block text-sm font-semibold" htmlFor="display-name">Nome completo</label>
            <input id="display-name" value={displayName} onChange={event => setDisplayName(event.target.value)} required className="mb-3 mt-2 h-12 w-full rounded-md border border-slate-300 px-4" />
            <label className="block text-sm font-semibold" htmlFor="church-code">Código da igreja</label>
            <input id="church-code" value={inviteCode} onChange={event => setInviteCode(event.target.value)} required className="mb-3 mt-2 h-12 w-full rounded-md border border-slate-300 px-4 uppercase" />
          </>
        )}

        <label className="block text-sm font-semibold" htmlFor="email">Email</label>
        <input id="email" type="email" value={email} onChange={event => setEmail(event.target.value)} required className="mb-3 mt-2 h-12 w-full rounded-md border border-slate-300 px-4" />
        <label className="block text-sm font-semibold" htmlFor="password">Senha</label>
        <input id="password" type="password" minLength={10} value={password} onChange={event => setPassword(event.target.value)} required className="mt-2 h-12 w-full rounded-md border border-slate-300 px-4" />

        {error && <p className="mt-3 rounded-md bg-red-50 px-3 py-2 text-sm text-red-700" role="alert">{error}</p>}
        <button type="submit" disabled={loading} className="mt-4 flex h-12 w-full items-center justify-center gap-2 rounded-md bg-indigo-700 px-5 font-semibold text-white disabled:opacity-60">
          {loading ? 'Aguarde...' : mode === 'login' ? 'Entrar na minha igreja' : 'Criar minha conta'}
          <ArrowRight size={18} />
        </button>
      </form>

      <InstallPwaButton />

      <footer className="flex justify-center pb-2">
        <Link to="/chamada-professor" className="text-sm font-semibold text-indigo-700">Acesso professor</Link>
      </footer>
    </main>
  )
}

function StudentHome() {
  const session = getSession()
  if (!session) return <Navigate to="/login" replace />

  const membership = session.user.memberships[0]
  if (membership.role === 'Admin' || membership.role === 'Superintendente') {
    return <Navigate to="/admin" replace />
  }
  const roleLabel = membership.role === 'Teacher'
    ? 'Modo Professor'
    : membership.role === 'Pastor'
      ? 'Modo Pastor'
      : 'Aluno'

  return (
    <>
      <PageShell title={`Olá, ${session.user.displayName.split(' ')[0]}!`} eyebrow={`${membership.churchName} • ${membership.className ?? roleLabel}`}>
        <section className="rounded-lg bg-indigo-700 p-5 text-white">
          <p className="text-sm font-semibold">Pílula de 2 min • Quarta</p>
          <h2 className="mt-3 text-xl font-bold">Ouvintes ou praticantes?</h2>
          <p className="mt-3 text-sm text-indigo-100">Progresso semanal • Lição 04 (Tiago 2)</p>
          <Link to="/licao-da-semana" className="mt-4 flex h-12 items-center justify-center rounded-md bg-white font-semibold text-indigo-700">
            Ler agora
          </Link>
        </section>

        <section className="mt-5">
          <h2 className="text-lg font-bold">Jornada da semana</h2>
          <Link to="/licao-da-semana" className="mt-3 flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
            <span>
              <strong className="block">Lição da semana</strong>
              <small className="text-slate-500">Texto base concluído</small>
            </span>
            <ArrowRight size={18} />
          </Link>
          <Link to="/quiz-da-licao" className="mt-3 flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
            <span>
              <strong className="block">Quiz da lição</strong>
              <small className="text-slate-500">5 perguntas rápidas</small>
            </span>
            <span className="rounded-full bg-amber-500 px-3 py-2 text-xs font-bold text-slate-900">Jogar</span>
          </Link>
          <Link to="/mural-da-turma" className="mt-3 flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
            <span>
              <strong className="block">Mural da turma</strong>
              <small className="text-slate-500">Pedidos e dúvidas</small>
            </span>
            <MessageCircle size={18} />
          </Link>
        </section>
      </PageShell>
      <BottomNavigation />
    </>
  )
}

type ClassItem = { id: string; name: string; ageRange?: string | null; theme?: string | null; isActive: boolean }
type StudentItem = { id: string; displayName: string; userId?: string | null; isVisitor: boolean; isActive: boolean }

function AdminClassesPage() {
  const session = getSession()
  const [classes, setClasses] = useState<ClassItem[]>([])
  const [students, setStudents] = useState<StudentItem[]>([])
  const [className, setClassName] = useState('')
  const [studentName, setStudentName] = useState('')
  const [selectedClass, setSelectedClass] = useState('')
  const [isVisitor, setIsVisitor] = useState(false)
  const [message, setMessage] = useState('')

  useEffect(() => {
    if (!session) return
    apiRequest<ClassItem[]>('/api/v1/classes').then(setClasses).catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar turmas'))
  }, [])

  async function createClass(event: FormEvent) {
    event.preventDefault()
    setMessage('')
    try {
      const created = await apiRequest<ClassItem>('/api/v1/classes', { method: 'POST', body: JSON.stringify({ name: className, ageRange: null, theme: null }) })
      setClasses(items => [...items, created])
      setSelectedClass(created.id)
      setClassName('')
      setMessage('Turma criada.')
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar turma.')
    }
  }

  async function loadStudents(classId: string) {
    setSelectedClass(classId)
    try {
      const result = await apiRequest<StudentItem[]>(`/api/v1/students?classId=${classId}`)
      setStudents(result)
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar alunos.')
    }
  }

  async function createStudent(event: FormEvent) {
    event.preventDefault()
    setMessage('')
    try {
      await apiRequest<StudentItem>('/api/v1/students', {
        method: 'POST',
        body: JSON.stringify({ displayName: studentName, isVisitor, classId: selectedClass || null, userId: null })
      })
      setStudentName('')
      setIsVisitor(false)
      if (selectedClass) await loadStudents(selectedClass)
      setMessage('Aluno ou visitante cadastrado.')
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao cadastrar aluno.')
    }
  }

  if (!session) return <Navigate to="/login" replace />

  return (
    <>
      <PageShell title="Turmas e alunos" eyebrow="Área administrativa">
        {message && <p className="mb-4 rounded-md bg-indigo-50 px-3 py-2 text-sm text-indigo-800" role="status">{message}</p>}
        <form onSubmit={createClass} className="rounded-lg border border-slate-200 bg-white p-4">
          <label className="text-sm font-semibold" htmlFor="class-name">Nova turma</label>
          <div className="mt-2 flex gap-2">
            <input id="class-name" value={className} onChange={event => setClassName(event.target.value)} required className="h-11 min-w-0 flex-1 rounded-md border border-slate-300 px-3" placeholder="Ex.: Turma Jovens" />
            <button type="submit" className="rounded-md bg-indigo-700 px-4 text-sm font-semibold text-white">Criar</button>
          </div>
        </form>

        <section className="mt-4">
          <h2 className="text-lg font-bold">Turmas</h2>
          <div className="mt-2 grid gap-2">
            {classes.map(item => (
              <button type="button" key={item.id} onClick={() => loadStudents(item.id)} className={`rounded-lg border p-4 text-left ${selectedClass === item.id ? 'border-indigo-500 bg-indigo-50' : 'border-slate-200 bg-white'}`}>
                <strong>{item.name}</strong>
              </button>
            ))}
          </div>
        </section>

        {selectedClass && (
          <form onSubmit={createStudent} className="mt-5 rounded-lg border border-slate-200 bg-white p-4">
            <label className="text-sm font-semibold" htmlFor="student-name">Novo aluno ou visitante</label>
            <input id="student-name" value={studentName} onChange={event => setStudentName(event.target.value)} required className="mt-2 h-11 w-full rounded-md border border-slate-300 px-3" />
            <label className="mt-3 flex items-center gap-2 text-sm"><input type="checkbox" checked={isVisitor} onChange={event => setIsVisitor(event.target.checked)} /> Visitante</label>
            <button type="submit" className="mt-3 h-11 w-full rounded-md bg-indigo-700 font-semibold text-white">Cadastrar na turma</button>
          </form>
        )}

        {students.length > 0 && (
          <section className="mt-5">
            <h2 className="text-lg font-bold">Alunos cadastrados</h2>
            <div className="mt-2 grid gap-2">
              {students.map(student => <div key={student.id} className="rounded-lg border border-slate-200 bg-white p-3"><strong>{student.displayName}</strong>{student.isVisitor && <span className="ml-2 text-xs text-amber-700">Visitante</span>}</div>)}
            </div>
          </section>
        )}
      </PageShell>
    </>
  )
}

function TeacherAttendancePage() {
  const session = getSession()
  const [classes, setClasses] = useState<ClassItem[]>([])
  const [students, setStudents] = useState<StudentItem[]>([])
  const [selectedClass, setSelectedClass] = useState('')
  const [lessonId] = useState(() => crypto.randomUUID())
  const [attendance, setAttendance] = useState<Record<string, OfflineAttendanceItem>>({})
  const [offering, setOffering] = useState('')
  const [message, setMessage] = useState('')

  useEffect(() => {
    if (!session) return
    apiRequest<ClassItem[]>('/api/v1/classes').then(setClasses).catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar turmas'))
  }, [])

  async function loadClass(classId: string) {
    setSelectedClass(classId)
    try {
      const result = await apiRequest<StudentItem[]>(`/api/v1/students?classId=${classId}`)
      setStudents(result)
      setAttendance(Object.fromEntries(result.map(student => [student.id, {
        studentId: student.id,
        present: false,
        broughtBible: false,
        broughtMagazine: false,
        isVisitor: student.isVisitor,
        isOnTime: false,
        offeringAmount: null,
        clientOperationId: crypto.randomUUID()
      }])))
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar alunos.')
    }
  }

  function updateItem(studentId: string, field: keyof OfflineAttendanceItem, value: boolean | number | null) {
    setAttendance(items => ({
      ...items,
      [studentId]: { ...items[studentId], [field]: value }
    }))
  }

  async function saveAttendance() {
    if (!selectedClass) return
    setMessage('')

    const items = Object.values(attendance).map(item => ({
      ...item,
      offeringAmount: offering.trim() ? Number(offering.replace(',', '.')) : null
    }))

    try {
      const batchId = crypto.randomUUID()
      await queueAttendance({ batchId, classId: selectedClass, lessonId, items, createdAt: new Date().toISOString(), synced: false })
      await syncPendingAttendance()
      setMessage('Chamada sincronizada.')
    } catch {
      setMessage('Sem conexão. A chamada ficou salva neste dispositivo e será sincronizada depois.')
    }
  }

  if (!session) return <Navigate to="/login" replace />

  return (
    <>
      <PageShell title="Chamada da turma" eyebrow="Área do professor">
        {message && <p className="mb-4 rounded-md bg-indigo-50 px-3 py-2 text-sm text-indigo-800" role="status">{message}</p>}
        <label className="block text-sm font-semibold" htmlFor="class-select">Turma</label>
        <select id="class-select" value={selectedClass} onChange={event => loadClass(event.target.value)} className="mt-2 h-12 w-full rounded-md border border-slate-300 bg-white px-3">
          <option value="">Selecione uma turma</option>
          {classes.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}
        </select>

        {selectedClass && (
          <>
            <label className="mt-4 block text-sm font-semibold" htmlFor="offering">Oferta recebida (opcional)</label>
            <input id="offering" inputMode="decimal" value={offering} onChange={event => setOffering(event.target.value)} className="mt-2 h-11 w-full rounded-md border border-slate-300 px-3" placeholder="R$ 0,00" />

            <div className="mt-4 grid gap-2">
              {students.map(student => {
                const item = attendance[student.id]
                if (!item) return null
                return (
                  <section key={student.id} className="rounded-lg border border-slate-200 bg-white p-3">
                    <strong>{student.displayName}</strong>
                    {student.isVisitor && <span className="ml-2 text-xs text-amber-700">Visitante</span>}
                    <div className="mt-3 grid grid-cols-2 gap-2 text-sm">
                      <label className="flex items-center gap-2"><input type="checkbox" checked={item.present} onChange={event => updateItem(student.id, 'present', event.target.checked)} /> Presente</label>
                      <label className="flex items-center gap-2"><input type="checkbox" checked={item.isOnTime} onChange={event => updateItem(student.id, 'isOnTime', event.target.checked)} /> Chegou no horário</label>
                      <label className="flex items-center gap-2"><input type="checkbox" checked={item.broughtBible} onChange={event => updateItem(student.id, 'broughtBible', event.target.checked)} /> Bíblia</label>
                      <label className="flex items-center gap-2"><input type="checkbox" checked={item.broughtMagazine} onChange={event => updateItem(student.id, 'broughtMagazine', event.target.checked)} /> Revista</label>
                    </div>
                  </section>
                )
              })}
            </div>

            <button type="button" onClick={saveAttendance} disabled={students.length === 0} className="mt-5 h-12 w-full rounded-md bg-indigo-700 font-semibold text-white disabled:opacity-50">Salvar e sincronizar chamada</button>
          </>
        )}
      </PageShell>
    </>
  )
}

function LessonPage() {
  const [lessons, setLessons] = useState<Array<{ id: string; title: string; lessonDate: string; bibleReference: string; summary: string; practicalChallenge: string }>>([])
  const [message, setMessage] = useState('')

  useEffect(() => {
    apiRequest<Array<{ id: string; title: string; lessonDate: string; bibleReference: string; summary: string; practicalChallenge: string }>>('/api/v1/lessons').then(setLessons).catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar lições'))
  }, [])

  function formatLessonDate(value: string) {
    const date = new Date(`${value.slice(0, 10)}T12:00:00`)
    return Number.isNaN(date.getTime())
      ? value
      : date.toLocaleDateString('pt-BR', { weekday: 'long', day: '2-digit', month: 'long' })
  }

  return (
    <>
      <PageShell title="Lição da semana" eyebrow="Estudo bíblico">
        {message && <p className="mb-3 rounded-md bg-red-50 p-3 text-sm text-red-700">{message}</p>}
        {lessons.length === 0 ? <p className="rounded-lg border border-slate-200 bg-white p-4 text-sm text-slate-500">Nenhuma lição publicada pela igreja.</p> : lessons.map(lesson => (
          <article key={lesson.id} className="mb-3 overflow-hidden rounded-lg border border-slate-200 bg-white">
            <div className="bg-indigo-700 px-4 py-3 text-white">
              <p className="text-xs font-semibold uppercase">{formatLessonDate(lesson.lessonDate)}</p>
              <h2 className="mt-1 text-lg font-bold">{lesson.title}</h2>
            </div>
            <div className="p-4">
              <p className="text-sm leading-6 text-slate-600">{lesson.summary}</p>
              <p className="mt-3 text-xs font-semibold text-indigo-700">Referência bíblica: {lesson.bibleReference}</p>
              <p className="mt-3 rounded-md bg-amber-50 p-3 text-sm"><strong>Desafio:</strong> {lesson.practicalChallenge}</p>
            </div>
          </article>
        ))}
      </PageShell>
      <BottomNavigation />
    </>
  )
}

type PrayerPost = {
  id: string
  kind: number
  text: string
  isAnonymous: boolean
  author: { name?: string | null; photoUrl?: string | null }
  reactions: { likeCount: number; prayingCount: number; currentUserReaction?: number | null }
}

function PrayerPage() {
  const [posts, setPosts] = useState<PrayerPost[]>([])
  const [text, setText] = useState('')
  const [kind, setKind] = useState<'Prayer' | 'Gratitude'>('Prayer')
  const [anonymous, setAnonymous] = useState(false)
  const [message, setMessage] = useState('')
  const [selectedReactionPost, setSelectedReactionPost] = useState<{ id: string; name: string; isAnonymous: boolean } | null>(null)
  const [reactionParticipants, setReactionParticipants] = useState<ReactionParticipant[]>([])
  const [reactionLoading, setReactionLoading] = useState(false)
  const [reactionError, setReactionError] = useState('')

  async function loadPosts() {
    try { setPosts(await apiRequest('/api/v1/prayers')) } catch (failure) { setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar mural') }
  }

  useEffect(() => { loadPosts() }, [])

  async function setReaction(postId: string, type: 0 | 1) {
    try {
      await apiRequest(`/api/v1/prayers/${postId}/reaction`, { method: 'PUT', body: JSON.stringify({ type }) })
      await loadPosts()
      if (selectedReactionPost?.id === postId) await loadReactionParticipants(postId)
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao reagir')
    }
  }

  async function removeReaction(postId: string) {
    try {
      await apiRequest(`/api/v1/prayers/${postId}/reaction`, { method: 'DELETE' })
      await loadPosts()
      if (selectedReactionPost?.id === postId) await loadReactionParticipants(postId)
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao remover reação')
    }
  }

  async function loadReactionParticipants(postId: string) {
    setReactionLoading(true)
    setReactionError('')
    try {
      const participants = await apiRequest<ReactionParticipant[]>(`/api/v1/prayers/${postId}/reactions`)
      setReactionParticipants(participants)
    } catch (failure) {
      setReactionError(failure instanceof Error ? failure.message : 'Erro ao carregar participantes')
    } finally {
      setReactionLoading(false)
    }
  }

  async function openParticipants(post: PrayerPost) {
    setSelectedReactionPost({
      id: post.id,
      name: post.isAnonymous ? 'Público anônimo' : post.author.name ?? 'Membro da igreja',
      isAnonymous: post.isAnonymous
    })
    setReactionParticipants([])
    await loadReactionParticipants(post.id)
  }

  const closeReactionModal = useCallback(() => setSelectedReactionPost(null), [])

  async function submit(event: FormEvent) {
    event.preventDefault()
    const session = getSession()
    const membership = session?.user.memberships[0]
    try {
      if (!membership?.classId) {
        setMessage('Sua conta não está vinculada a uma turma.')
        return
      }
      await apiRequest('/api/v1/prayers', { method: 'POST', body: JSON.stringify({ classId: membership.classId, kind: kind === 'Prayer' ? 0 : 1, text, isAnonymous: anonymous }) })
      setText('')
      await loadPosts()
    } catch (failure) { setMessage(failure instanceof Error ? failure.message : 'Erro ao publicar') }
  }

  return (
    <>
      <PageShell title="Mural da turma" eyebrow="Oração e gratidão">
        {message && <p className="mb-3 text-sm text-red-700">{message}</p>}
        <form onSubmit={submit} className="rounded-lg border border-slate-200 bg-white p-4">
          <div className="grid grid-cols-2 gap-2">
            <button type="button" onClick={() => setKind('Prayer')} className={`h-10 rounded-md ${kind === 'Prayer' ? 'bg-indigo-700 text-white' : 'bg-slate-100'}`}>Pedido</button>
            <button type="button" onClick={() => setKind('Gratitude')} className={`h-10 rounded-md ${kind === 'Gratitude' ? 'bg-indigo-700 text-white' : 'bg-slate-100'}`}>Gratidão</button>
          </div>
          <textarea value={text} onChange={event => setText(event.target.value)} required rows={4} className="mt-3 w-full rounded-md border border-slate-300 p-3" placeholder="Compartilhe com a turma" />
          <label className="mt-3 flex items-center gap-2 text-sm"><input type="checkbox" checked={anonymous} onChange={event => setAnonymous(event.target.checked)} /> Enviar anonimamente</label>
          <button type="submit" className="mt-3 h-11 w-full rounded-md bg-indigo-700 font-semibold text-white">Publicar</button>
        </form>
        <div className="mt-4 grid gap-3">
          {posts.map(post => (
            <article key={post.id} className="rounded-lg border border-slate-200 bg-white p-4">
              <div className="flex items-center gap-3">
                {!post.isAnonymous && post.author.photoUrl
                  ? <img src={`${getApiBaseUrl()}${post.author.photoUrl}`} alt="" className="h-10 w-10 rounded-full object-cover" />
                  : <div className="flex h-10 w-10 items-center justify-center rounded-full bg-indigo-100 text-indigo-700"><UserRound size={20} /></div>}
                <div>
                  <p className="text-xs font-semibold text-indigo-700">{post.kind === 1 ? 'Gratidão' : 'Pedido de oração'}</p>
                  <p className="text-sm font-semibold">{post.isAnonymous ? 'Público anônimo' : post.author.name ?? 'Membro da igreja'}</p>
                </div>
              </div>
              <p className="mt-3 text-sm leading-6">{post.text}</p>
              <div className="mt-4 flex items-center gap-2 border-t border-slate-100 pt-3">
                <button type="button" onClick={() => post.reactions.currentUserReaction === 0 ? removeReaction(post.id) : setReaction(post.id, 0)} className={`flex h-10 items-center gap-2 rounded-md px-3 text-sm font-semibold ${post.reactions.currentUserReaction === 0 ? 'bg-indigo-700 text-white' : 'bg-slate-100 text-slate-700'}`}>
                  <span aria-hidden="true" className="text-base">👍</span> Curtir <span>{post.reactions.likeCount}</span>
                </button>
                <button type="button" onClick={() => post.reactions.currentUserReaction === 1 ? removeReaction(post.id) : setReaction(post.id, 1)} className={`flex h-10 items-center gap-2 rounded-md px-3 text-sm font-semibold ${post.reactions.currentUserReaction === 1 ? 'bg-rose-600 text-white' : 'bg-slate-100 text-slate-700'}`}>
                  <span aria-hidden="true" className="text-base">🙏</span> Em oração <span>{post.reactions.prayingCount}</span>
                </button>
              </div>
              {(post.reactions.likeCount + post.reactions.prayingCount) > 0 && (
                <button type="button" onClick={() => void openParticipants(post)} className="mt-3 min-h-11 text-sm font-semibold text-indigo-700">Ver quem interagiu</button>
              )}
            </article>
          ))}
        </div>
      </PageShell>
      <BottomNavigation />
      {selectedReactionPost && (
        <ReactionModal
          isOpen
          postName={selectedReactionPost.name}
          isAnonymous={selectedReactionPost.isAnonymous}
          likeCount={posts.find(post => post.id === selectedReactionPost.id)?.reactions.likeCount ?? 0}
          prayingCount={posts.find(post => post.id === selectedReactionPost.id)?.reactions.prayingCount ?? 0}
          participants={reactionParticipants}
          loading={reactionLoading}
          error={reactionError}
          onClose={closeReactionModal}
          onRetry={() => void loadReactionParticipants(selectedReactionPost.id)}
        />
      )}
    </>
  )
}

function StorePage() {
  const session = getSession()
  const [rewards, setRewards] = useState<Array<{ id: string; name: string; description?: string; xpCost: number; stock: number }>>([])
  const [message, setMessage] = useState('')
  const [photoUrl, setPhotoUrl] = useState(session?.user.photoUrl ?? null)
  const [previewUrl, setPreviewUrl] = useState<string | null>(null)
  const [uploading, setUploading] = useState(false)
  const [quizHistory, setQuizHistory] = useState<Array<{ attemptId: string; quizId: string; correctCount: number; totalCount: number; points: number; submittedAt: string }>>([])

  useEffect(() => {
    apiRequest<Array<{ id: string; name: string; description?: string; xpCost: number; stock: number }>>('/api/v1/rewards').then(setRewards).catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar loja'))
    apiRequest<Array<{ attemptId: string; quizId: string; correctCount: number; totalCount: number; points: number; submittedAt: string }>>('/api/v1/quizzes/history')
      .then(setQuizHistory)
      .catch(() => setQuizHistory([]))
  }, [])

  async function redeem(rewardId: string) {
    try {
      await apiRequest('/api/v1/rewards/redeem', { method: 'POST', body: JSON.stringify({ rewardId }) })
      setMessage('Recompensa resgatada.')
    } catch (failure) { setMessage(failure instanceof Error ? failure.message : 'Erro ao resgatar') }
  }

  async function uploadPhoto(file: File) {
    if (file.size > 2 * 1024 * 1024) {
      setMessage('Selecione uma imagem de até 2 MB.')
      return
    }
    setUploading(true)
    setMessage('')
    try {
      const form = new FormData()
      form.append('file', file)
      const result = await apiRequest<{ photoUrl: string }>('/api/v1/profile/photo', { method: 'POST', body: form })
      setPhotoUrl(result.photoUrl)
      setPreviewUrl(null)
      if (session) {
        saveSession({ ...session, user: { ...session.user, photoUrl: result.photoUrl } })
      }
      setMessage('Foto atualizada.')
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao enviar foto')
    } finally {
      setUploading(false)
    }
  }

  async function removePhoto() {
    setUploading(true)
    setMessage('')
    try {
      await apiRequest('/api/v1/profile/photo', { method: 'DELETE' })
      setPhotoUrl(null)
      setPreviewUrl(null)
      if (session) saveSession({ ...session, user: { ...session.user, photoUrl: null } })
      setMessage('Foto removida.')
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao remover foto')
    } finally {
      setUploading(false)
    }
  }

  return (
    <>
      <PageShell title="Perfil e loja" eyebrow="Saldo de XP">
        {message && <p className="mb-3 rounded-md bg-indigo-50 p-3 text-sm" role="status">{message}</p>}
        {session && (
          <section className="mb-5 rounded-lg border border-slate-200 bg-white p-4">
            <div className="flex items-center gap-4">
              {previewUrl || photoUrl
                ? <img src={previewUrl ?? `${getApiBaseUrl()}${photoUrl}`} alt={`Foto de ${session.user.displayName}`} className="h-20 w-20 rounded-full object-cover" />
                : <div className="flex h-20 w-20 items-center justify-center rounded-full bg-indigo-100 text-indigo-700"><UserRound size={36} /></div>}
              <div className="min-w-0 flex-1">
                <h2 className="truncate font-bold">{session.user.displayName}</h2>
                <p className="mt-1 truncate text-sm text-slate-500">{session.user.email}</p>
              </div>
            </div>
            <div className="mt-4 flex gap-2">
              <label className="flex h-10 cursor-pointer items-center justify-center rounded-md bg-indigo-700 px-3 text-sm font-semibold text-white">
                {uploading ? 'Aguarde...' : 'Alterar foto'}
                <input type="file" accept="image/jpeg,image/png,image/webp" className="hidden" disabled={uploading} onChange={event => {
                  const file = event.target.files?.[0]
                  if (!file) return
                  setPreviewUrl(URL.createObjectURL(file))
                  void uploadPhoto(file)
                }} />
              </label>
              {photoUrl && <button type="button" disabled={uploading} onClick={removePhoto} className="h-10 rounded-md border border-slate-200 px-3 text-sm font-semibold text-slate-600">Remover</button>}
            </div>
          </section>
        )}
        {quizHistory.length > 0 && (
          <section className="mb-5 rounded-lg border border-slate-200 bg-white p-4">
            <h2 className="font-bold">Histórico de quizzes</h2>
            <div className="mt-3 grid gap-2">
              {quizHistory.slice(0, 5).map(item => (
                <article key={item.attemptId} className="flex items-center justify-between rounded-md bg-slate-50 px-3 py-2 text-sm">
                  <span>{item.correctCount}/{item.totalCount} acertos</span>
                  <strong className="text-indigo-700">{item.points} XP</strong>
                </article>
              ))}
            </div>
          </section>
        )}
        <h2 className="mb-3 font-bold">Loja da turma</h2>
        <div className="grid gap-3">
          {rewards.map(reward => <article key={reward.id} className="rounded-lg border border-slate-200 bg-white p-4"><h2 className="font-bold">{reward.name}</h2>{reward.description && <p className="mt-1 text-sm text-slate-500">{reward.description}</p>}<div className="mt-3 flex items-center justify-between"><span className="text-sm font-semibold text-indigo-700">{reward.xpCost} XP</span><button type="button" onClick={() => redeem(reward.id)} className="rounded-md bg-amber-500 px-3 py-2 text-sm font-bold">Resgatar</button></div></article>)}
        </div>
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function QuizPage() {
  const [quizzes, setQuizzes] = useState<Array<{ id: string; title: string; lessonId: string }>>([])
  const [selectedId, setSelectedId] = useState('')
  const [quiz, setQuiz] = useState<{ id: string; title: string; questions: Array<{ id: string; prompt: string; options: string[]; bibleReference: string; points: number }> } | null>(null)
  const [answers, setAnswers] = useState<Record<string, number>>({})
  const [result, setResult] = useState<{ correct: number; total: number; points: number; alreadySubmitted: boolean } | null>(null)
  const [message, setMessage] = useState('')
  const [loading, setLoading] = useState(false)
  const [currentIndex, setCurrentIndex] = useState(0)

  useEffect(() => {
    apiRequest<Array<{ id: string; title: string; lessonId: string }>>('/api/v1/quizzes')
      .then(items => {
        setQuizzes(items)
        if (items.length) setSelectedId(items[0].id)
      })
      .catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar quizzes'))
  }, [])

  useEffect(() => {
    if (!selectedId) return
    setQuiz(null)
    setAnswers({})
    setResult(null)
    setCurrentIndex(0)
    apiRequest<{ id: string; title: string; questions: Array<{ id: string; prompt: string; options: string[]; bibleReference: string; points: number }> }>(`/api/v1/quizzes/${selectedId}`)
      .then(setQuiz)
      .catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar quiz'))
  }, [selectedId])

  async function submit() {
    if (!quiz) return
    if (quiz.questions.some(question => answers[question.id] === undefined)) {
      setMessage('Responda todas as perguntas.')
      return
    }
    setLoading(true)
    setMessage('')
    try {
      const result = await apiRequest<{ correct: number; total: number; points: number; alreadySubmitted: boolean }>('/api/v1/quizzes/submit', {
        method: 'POST',
        body: JSON.stringify({ quizId: quiz.id, attemptId: crypto.randomUUID(), answers: quiz.questions.map(question => answers[question.id]) })
      })
      setResult(result)
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao enviar respostas')
    } finally {
      setLoading(false)
    }
  }

  function nextQuestion() {
    if (!quiz) return
    const question = quiz.questions[currentIndex]
    if (answers[question.id] === undefined) {
      setMessage('Selecione uma resposta antes de continuar.')
      return
    }
    setMessage('')
    if (currentIndex < quiz.questions.length - 1) {
      setCurrentIndex(value => value + 1)
    } else {
      void submit()
    }
  }

  return (
    <>
      <PageShell title="Quiz da lição" eyebrow="Aprendizagem bíblica">
        {message && <p className="mb-3 rounded-md bg-red-50 p-3 text-sm text-red-700">{message}</p>}
        {quizzes.length > 0 && (
          <label className="block text-sm font-semibold" htmlFor="quiz-select">Selecione o quiz
            <select id="quiz-select" value={selectedId} onChange={event => setSelectedId(event.target.value)} className="mt-2 h-12 w-full rounded-md border border-slate-300 bg-white px-3">
              {quizzes.map(item => <option key={item.id} value={item.id}>{item.title}</option>)}
            </select>
          </label>
        )}
        {quiz && !result && (
          <div className="mt-4 grid gap-4">
            {(() => {
              const question = quiz.questions[currentIndex]
              if (!question) return null
              const progress = quiz.questions.length ? ((currentIndex + 1) / quiz.questions.length) * 100 : 0
              return (
                <>
                  <div>
                    <div className="mb-2 flex items-center justify-between text-xs font-semibold text-slate-500">
                      <span>Pergunta {currentIndex + 1} de {quiz.questions.length}</span>
                      <span className="text-amber-700">+{question.points} XP</span>
                    </div>
                    <div className="h-2 overflow-hidden rounded-full bg-slate-200"><div className="h-full rounded-full bg-indigo-700 transition-all" style={{ width: `${progress}%` }} /></div>
                  </div>
                  <section className="rounded-lg border border-slate-200 bg-white p-4">
                    <h2 className="text-lg font-bold">{question.prompt}</h2>
                    <div className="mt-4 grid gap-2">
                      {question.options.map((option, optionIndex) => (
                        <label key={optionIndex} className={`flex min-h-12 items-center gap-3 rounded-md border px-3 text-sm ${answers[question.id] === optionIndex ? 'border-indigo-700 bg-indigo-50' : 'border-slate-200'}`}>
                          <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-full bg-slate-100 font-bold">{String.fromCharCode(65 + optionIndex)}</span>
                          <input type="radio" name={question.id} checked={answers[question.id] === optionIndex} onChange={() => setAnswers(current => ({ ...current, [question.id]: optionIndex }))} />
                          {option}
                        </label>
                      ))}
                    </div>
                    <p className="mt-3 text-xs text-slate-500">Referência: {question.bibleReference}</p>
                  </section>
                  <button type="button" disabled={loading} onClick={nextQuestion} className="h-12 rounded-md bg-indigo-700 font-semibold text-white disabled:opacity-60">
                    {loading ? 'Aguarde...' : currentIndex < quiz.questions.length - 1 ? 'Próxima pergunta' : 'Enviar respostas'}
                  </button>
                </>
              )
            })()}
          </div>
        )}
        {result && (
          <section className="rounded-lg border border-slate-200 bg-white p-5 text-center">
            <p className="text-sm font-semibold text-indigo-700">Resultado</p>
            <h2 className="mt-2 text-3xl font-bold">{result.correct}/{result.total}</h2>
            <p className="mt-2 text-sm text-slate-600">{result.points} XP conquistados</p>
            {result.alreadySubmitted && <p className="mt-2 text-xs text-slate-500">Esta tentativa já havia sido enviada.</p>}
            <button type="button" onClick={() => { setResult(null); setAnswers({}) }} className="mt-5 h-11 rounded-md border border-slate-200 px-4 text-sm font-semibold">Responder novamente</button>
          </section>
        )}
        {!quizzes.length && !message && <p className="rounded-lg border border-slate-200 bg-white p-4 text-sm text-slate-500">Nenhum quiz publicado pela igreja.</p>}
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function FamilyPage() {
  const [children, setChildren] = useState<Array<{ studentId: string; displayName: string; classId: string; className: string }>>([])
  const [lesson, setLesson] = useState<{ lessonId: string; title: string; lessonDate: string; bibleReference: string; summary: string; practicalChallenge: string } | null>(null)
  const [message, setMessage] = useState('')

  useEffect(() => {
    apiRequest<Array<{ studentId: string; displayName: string; classId: string; className: string }>>('/api/v1/family/children')
      .then(setChildren)
      .catch(failure => setMessage(failure instanceof Error ? failure.message : 'Não foi possível carregar os filhos'))
    apiRequest<{ lessonId: string; title: string; lessonDate: string; bibleReference: string; summary: string; practicalChallenge: string }>('/api/v1/family/lesson')
      .then(setLesson)
      .catch(() => setLesson(null))
  }, [])

  return (
    <>
      <PageShell title="Modo família" eyebrow="Conversas em casa">
        {message && <p className="mb-3 rounded-md bg-red-50 p-3 text-sm text-red-700">{message}</p>}
        {children.length === 0 && <p className="rounded-lg border border-slate-200 bg-white p-4 text-sm text-slate-500">Nenhuma criança vinculada ao seu responsável.</p>}
        {children.map(child => (
          <article key={child.studentId} className="mb-3 rounded-lg border border-slate-200 bg-white p-4">
            <p className="text-xs font-semibold text-indigo-700">{child.className}</p>
            <h2 className="mt-1 font-bold">{child.displayName}</h2>
          </article>
        ))}
        {lesson && (
          <section className="mt-4 rounded-lg border border-slate-200 bg-white p-4">
            <p className="text-xs font-semibold text-indigo-700">Lição da semana</p>
            <h2 className="mt-1 text-lg font-bold">{lesson.title}</h2>
            <p className="mt-2 text-sm text-slate-600">{lesson.summary}</p>
            <p className="mt-3 text-sm font-semibold">Pergunta em família</p>
            <p className="mt-1 rounded-md bg-amber-50 p-3 text-sm">Como podemos praticar esta lição em casa?</p>
            <p className="mt-3 text-sm"><strong>Desafio:</strong> {lesson.practicalChallenge}</p>
          </section>
        )}
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function PastoralPage() {
  const [absences, setAbsences] = useState<Array<{ studentId: string; studentName: string; classId: string; className: string; consecutiveAbsences: number; lastRecordedAt: string }>>([])
  const [doubts, setDoubts] = useState<Array<{ id: string; text: string; isAnonymous: boolean; createdAt: string }>>([])
  const [followUps, setFollowUps] = useState<Array<{ id: string; studentId: string; studentName: string; classId: string; className: string; status: number; notes?: string | null }>>([])
  const [message, setMessage] = useState('')

  useEffect(() => {
    apiRequest<Array<{ studentId: string; studentName: string; classId: string; className: string; consecutiveAbsences: number; lastRecordedAt: string }>>('/api/v1/pastoral/absences?minimumAbsences=2')
      .then(setAbsences)
      .catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar ausências'))
    apiRequest<Array<{ id: string; text: string; isAnonymous: boolean; createdAt: string }>>('/api/v1/doubts')
      .then(setDoubts)
      .catch(() => setDoubts([]))
    apiRequest<Array<{ id: string; studentId: string; studentName: string; classId: string; className: string; status: number; notes?: string | null }>>('/api/v1/pastoral/follow-ups')
      .then(setFollowUps)
      .catch(() => setFollowUps([]))
  }, [])

  async function createFollowUp(studentId: string, classId: string) {
    try {
      await apiRequest('/api/v1/pastoral/follow-ups', { method: 'POST', body: JSON.stringify({ studentId, classId, doubtId: null, notes: null }) })
      setMessage('Acompanhamento iniciado.')
      const items = await apiRequest<Array<{ id: string; studentId: string; studentName: string; classId: string; className: string; status: number; notes?: string | null }>>('/api/v1/pastoral/follow-ups')
      setFollowUps(items)
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao iniciar acompanhamento')
    }
  }

  async function updateFollowUp(followUpId: string) {
    try {
      await apiRequest(`/api/v1/pastoral/follow-ups/${followUpId}`, { method: 'PUT', body: JSON.stringify({ status: 1, notes: 'Contato realizado.', whatsAppLink: null }) })
      setMessage('Contato registrado.')
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao atualizar acompanhamento')
    }
  }

  return (
    <>
      <PageShell title="Cuidado pastoral" eyebrow="Alunos e dúvidas">
        {message && <p className="mb-3 rounded-md bg-indigo-50 p-3 text-sm text-indigo-800">{message}</p>}
        <h2 className="font-bold">Ausências consecutivas</h2>
        {absences.length === 0 && <p className="mt-2 rounded-lg border border-slate-200 bg-white p-4 text-sm text-slate-500">Nenhum aluno no radar atual.</p>}
        <div className="mt-2 grid gap-2">
          {absences.map(item => (
            <article key={item.studentId} className="rounded-lg border border-slate-200 bg-white p-4">
              <div className="flex items-center justify-between gap-3">
                <div><strong>{item.studentName}</strong><p className="text-xs text-slate-500">{item.className} • {item.consecutiveAbsences} ausências</p></div>
                <button type="button" onClick={() => createFollowUp(item.studentId, item.classId)} className="h-10 rounded-md bg-indigo-700 px-3 text-sm font-semibold text-white">Iniciar</button>
              </div>
            </article>
          ))}
        </div>
        <h2 className="mt-5 font-bold">Acompanhamentos</h2>
        <div className="mt-2 grid gap-2">
          {followUps.map(item => (
            <article key={item.id} className="rounded-lg border border-slate-200 bg-white p-4">
              <div className="flex items-center justify-between gap-3">
                <div><strong>{item.studentName}</strong><p className="text-xs text-slate-500">{item.className}</p></div>
                <button type="button" onClick={() => updateFollowUp(item.id)} className="h-10 rounded-md border border-slate-200 px-3 text-sm font-semibold">Contatado</button>
              </div>
            </article>
          ))}
        </div>
        <h2 className="mt-5 font-bold">Dúvidas enviadas</h2>
        {doubts.length === 0 && <p className="mt-2 text-sm text-slate-500">Nenhuma dúvida pendente.</p>}
        <div className="mt-2 grid gap-2">
          {doubts.map(doubt => <article key={doubt.id} className="rounded-lg border border-slate-200 bg-white p-4"><p className="text-sm">{doubt.text}</p></article>)}
        </div>
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function App() {
  return (
    <BrowserRouter basename="/ebd-conecta">
      <Routes>
        <Route path="/" element={<Navigate to="/login" replace />} />
        <Route path="/login" element={<ConnectionPage />} />
        <Route path="/inicio-aluno" element={<StudentHome />} />
        <Route path="/licao-da-semana" element={<LessonPage />} />
        <Route path="/quiz-da-licao" element={<QuizPage />} />
        <Route path="/mural-da-turma" element={<PrayerPage />} />
        <Route path="/perfil-e-loja" element={<StorePage />} />
        <Route path="/modo-familia" element={<FamilyPage />} />
        <Route path="/chamada-professor" element={<TeacherAttendancePage />} />
        <Route path="/cuidado-pastoral" element={<PastoralPage />} />
        <Route path="/admin/turmas" element={<AdminClassesPage />} />
        <Route path="/admin" element={<AdminAreaPage />} />
        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
