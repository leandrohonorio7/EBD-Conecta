import { useEffect, useState, type FormEvent, type ReactNode } from 'react'
import { BrowserRouter, Link, Navigate, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { ArrowRight, BookOpen, House, LogOut, MessageCircle, UserRound, Users } from 'lucide-react'
import { apiRequest, clearSession, getSession, saveSession, type AuthSession } from './auth'
import { queueAttendance, syncPendingAttendance, type OfflineAttendanceItem } from './offlineAttendance'

const navItems = [
  { path: '/inicio-aluno', label: 'InÃ­cio', icon: House },
  { path: '/licao-da-semana', label: 'LiÃ§Ãµes', icon: BookOpen },
  { path: '/mural-da-turma', label: 'Turma', icon: Users },
  { path: '/perfil-e-loja', label: 'Perfil', icon: UserRound }
]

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
      // A sessÃ£o local Ã© limpa mesmo quando o servidor estiver indisponÃ­vel.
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
      navigate('/inicio-aluno', { replace: true })
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : 'NÃ£o foi possÃ­vel entrar.')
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
        <h1 className="mt-2 text-3xl font-bold">Conecte-se Ã  sua Escola BÃ­blica</h1>
        <p className="mt-3 text-sm text-slate-500">Digite o cÃ³digo da sua igreja para acessar sua turma.</p>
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
            <label className="block text-sm font-semibold" htmlFor="church-code">CÃ³digo da igreja</label>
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
  const roleLabel = membership.role === 'Teacher' ? 'Modo Professor' : membership.role === 'Admin' ? 'Modo Administrador' : 'Aluno'

  return (
    <>
      <PageShell title={`OlÃ¡, ${session.user.displayName.split(' ')[0]}!`} eyebrow={`${membership.churchName} â€¢ ${membership.className ?? roleLabel}`}>
        <section className="rounded-lg bg-indigo-700 p-5 text-white">
          <p className="text-sm font-semibold">PÃ­lula de 2 min â€¢ Quarta</p>
          <h2 className="mt-3 text-xl font-bold">Ouvintes ou praticantes?</h2>
          <p className="mt-3 text-sm text-indigo-100">Progresso semanal â€¢ LiÃ§Ã£o 04 (Tiago 2)</p>
          <Link to="/licao-da-semana" className="mt-4 flex h-12 items-center justify-center rounded-md bg-white font-semibold text-indigo-700">
            Ler agora
          </Link>
        </section>

        <section className="mt-5">
          <h2 className="text-lg font-bold">Jornada da semana</h2>
          <Link to="/licao-da-semana" className="mt-3 flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
            <span>
              <strong className="block">LiÃ§Ã£o da semana</strong>
              <small className="text-slate-500">Texto base concluÃ­do</small>
            </span>
            <ArrowRight size={18} />
          </Link>
          <Link to="/quiz-da-licao" className="mt-3 flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
            <span>
              <strong className="block">Quiz da liÃ§Ã£o</strong>
              <small className="text-slate-500">5 perguntas rÃ¡pidas</small>
            </span>
            <span className="rounded-full bg-amber-500 px-3 py-2 text-xs font-bold text-slate-900">Jogar</span>
          </Link>
          <Link to="/mural-da-turma" className="mt-3 flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
            <span>
              <strong className="block">Mural da turma</strong>
              <small className="text-slate-500">Pedidos e dÃºvidas</small>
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
      <PageShell title="Turmas e alunos" eyebrow="Ãrea administrativa">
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
      setMessage('Sem conexÃ£o. A chamada ficou salva neste dispositivo e serÃ¡ sincronizada depois.')
    }
  }

  if (!session) return <Navigate to="/login" replace />

  return (
    <>
      <PageShell title="Chamada da turma" eyebrow="Ãrea do professor">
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
                      <label className="flex items-center gap-2"><input type="checkbox" checked={item.isOnTime} onChange={event => updateItem(student.id, 'isOnTime', event.target.checked)} /> Chegou no horÃ¡rio</label>
                      <label className="flex items-center gap-2"><input type="checkbox" checked={item.broughtBible} onChange={event => updateItem(student.id, 'broughtBible', event.target.checked)} /> BÃ­blia</label>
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
    apiRequest<Array<{ id: string; title: string; lessonDate: string; bibleReference: string; summary: string; practicalChallenge: string }>>('/api/v1/lessons').then(setLessons).catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar liÃ§Ãµes'))
  }, [])

  return (
    <>
      <PageShell title="LiÃ§Ã£o da semana" eyebrow="Estudo bÃ­blico">
        {message && <p className="mb-3 rounded-md bg-red-50 p-3 text-sm text-red-700">{message}</p>}
        {lessons.length === 0 ? <p className="rounded-lg border border-slate-200 bg-white p-4 text-sm text-slate-500">Nenhuma liÃ§Ã£o publicada pela igreja.</p> : lessons.map(lesson => (
          <article key={lesson.id} className="mb-3 rounded-lg border border-slate-200 bg-white p-4">
            <p className="text-xs font-semibold text-indigo-700">{lesson.lessonDate}</p>
            <h2 className="mt-1 text-lg font-bold">{lesson.title}</h2>
            <p className="mt-2 text-sm text-slate-600">{lesson.summary}</p>
            <p className="mt-3 text-xs font-semibold text-slate-500">ReferÃªncia: {lesson.bibleReference}</p>
            <p className="mt-3 rounded-md bg-amber-50 p-3 text-sm">Desafio: {lesson.practicalChallenge}</p>
          </article>
        ))}
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function PrayerPage() {
  const [posts, setPosts] = useState<Array<{ id: string; kind: number; text: string; isAnonymous: boolean }>>([])
  const [text, setText] = useState('')
  const [kind, setKind] = useState<'Prayer' | 'Gratitude'>('Prayer')
  const [anonymous, setAnonymous] = useState(false)
  const [message, setMessage] = useState('')

  async function loadPosts() {
    try { setPosts(await apiRequest('/api/v1/prayers')) } catch (failure) { setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar mural') }
  }

  useEffect(() => { loadPosts() }, [])

  async function submit(event: FormEvent) {
    event.preventDefault()
    const session = getSession()
    const membership = session?.user.memberships[0]
    try {
      await apiRequest('/api/v1/prayers', { method: 'POST', body: JSON.stringify({ classId: membership?.churchId, kind: kind === 'Prayer' ? 0 : 1, text, isAnonymous: anonymous }) })
      setText('')
      await loadPosts()
    } catch (failure) { setMessage(failure instanceof Error ? failure.message : 'Erro ao publicar') }
  }

  return (
    <>
      <PageShell title="Mural da turma" eyebrow="OraÃ§Ã£o e gratidÃ£o">
        {message && <p className="mb-3 text-sm text-red-700">{message}</p>}
        <form onSubmit={submit} className="rounded-lg border border-slate-200 bg-white p-4">
          <div className="grid grid-cols-2 gap-2">
            <button type="button" onClick={() => setKind('Prayer')} className={`h-10 rounded-md ${kind === 'Prayer' ? 'bg-indigo-700 text-white' : 'bg-slate-100'}`}>Pedido</button>
            <button type="button" onClick={() => setKind('Gratitude')} className={`h-10 rounded-md ${kind === 'Gratitude' ? 'bg-indigo-700 text-white' : 'bg-slate-100'}`}>GratidÃ£o</button>
          </div>
          <textarea value={text} onChange={event => setText(event.target.value)} required rows={4} className="mt-3 w-full rounded-md border border-slate-300 p-3" placeholder="Compartilhe com a turma" />
          <label className="mt-3 flex items-center gap-2 text-sm"><input type="checkbox" checked={anonymous} onChange={event => setAnonymous(event.target.checked)} /> Enviar anonimamente</label>
          <button type="submit" className="mt-3 h-11 w-full rounded-md bg-indigo-700 font-semibold text-white">Publicar</button>
        </form>
        <div className="mt-4 grid gap-2">
          {posts.map(post => <article key={post.id} className="rounded-lg border border-slate-200 bg-white p-4"><p className="text-xs font-semibold text-indigo-700">{post.kind === 1 ? 'GratidÃ£o' : 'Pedido de oraÃ§Ã£o'}</p><p className="mt-2 text-sm">{post.text}</p></article>)}
        </div>
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function StorePage() {
  const [rewards, setRewards] = useState<Array<{ id: string; name: string; description?: string; xpCost: number; stock: number }>>([])
  const [message, setMessage] = useState('')

  useEffect(() => { apiRequest<Array<{ id: string; name: string; description?: string; xpCost: number; stock: number }>>('/api/v1/rewards').then(setRewards).catch(failure => setMessage(failure instanceof Error ? failure.message : 'Erro ao carregar loja')) }, [])

  async function redeem(rewardId: string) {
    try {
      await apiRequest('/api/v1/rewards/redeem', { method: 'POST', body: JSON.stringify({ rewardId }) })
      setMessage('Recompensa resgatada.')
    } catch (failure) { setMessage(failure instanceof Error ? failure.message : 'Erro ao resgatar') }
  }

  return (
    <>
      <PageShell title="Perfil e loja" eyebrow="Saldo de XP">
        {message && <p className="mb-3 rounded-md bg-indigo-50 p-3 text-sm">{message}</p>}
        <div className="grid gap-3">
          {rewards.map(reward => <article key={reward.id} className="rounded-lg border border-slate-200 bg-white p-4"><h2 className="font-bold">{reward.name}</h2>{reward.description && <p className="mt-1 text-sm text-slate-500">{reward.description}</p>}<div className="mt-3 flex items-center justify-between"><span className="text-sm font-semibold text-indigo-700">{reward.xpCost} XP</span><button type="button" onClick={() => redeem(reward.id)} className="rounded-md bg-amber-500 px-3 py-2 text-sm font-bold">Resgatar</button></div></article>)}
        </div>
      </PageShell>
      <BottomNavigation />
    </>
  )
}

function RoutedPage({ title, description }: { title: string; description: string }) {
  return (
    <>
      <PageShell title={title} eyebrow="EBD Conecta">
        <section className="rounded-lg border border-slate-200 bg-white p-5">
          <p className="text-sm leading-6 text-slate-600">{description}</p>
        </section>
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
        <Route path="/quiz-da-licao" element={<RoutedPage title="Quiz da liÃ§Ã£o" description="Perguntas e feedback bÃ­blico do conteÃºdo da semana." />} />
        <Route path="/mural-da-turma" element={<PrayerPage />} />
        <Route path="/perfil-e-loja" element={<StorePage />} />
        <Route path="/modo-familia" element={<RoutedPage title="Modo famÃ­lia" description="Resumo da liÃ§Ã£o e perguntas para conversar em casa." />} />
        <Route path="/chamada-professor" element={<TeacherAttendancePage />} />
        <Route path="/cuidado-pastoral" element={<RoutedPage title="Cuidado pastoral" description="Alunos ausentes e dÃºvidas enviadas para acompanhamento." />} />
        <Route path="/admin/turmas" element={<AdminClassesPage />} />
        <Route path="*" element={<Navigate to="/login" replace />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
