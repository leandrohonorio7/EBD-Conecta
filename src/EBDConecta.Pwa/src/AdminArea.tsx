import { useEffect, useState, type FormEvent } from 'react'
import { Link, Navigate } from 'react-router-dom'
import { apiRequest, getSession } from './auth'

type Tab = 'visao' | 'igreja' | 'usuarios' | 'turmas' | 'alunos' | 'licoes' | 'quizzes' | 'recompensas'

type Dashboard = {
  classes: number
  students: number
  users: number
  lessons: number
  quizzes: number
  prayerPosts: number
  rewards: number
  pastoralFollowUps: number
}

type AdminUser = {
  id: string
  displayName: string
  email: string
  role: string
  isActive: boolean
  classId?: string | null
  className?: string | null
}

type ClassItem = { id: string; name: string; ageRange?: string | null; theme?: string | null; isActive: boolean }
type StudentItem = { id: string; displayName: string; userId?: string | null; isVisitor: boolean; isActive: boolean }
type LessonItem = { id: string; title: string; lessonDate: string; bibleReference: string; summary: string; practicalChallenge: string }
type QuizItem = { id: string; title: string; lessonId: string }
type RewardItem = { id: string; name: string; description?: string; xpCost: number; stock: number; isActive: boolean }

export function AdminAreaPage() {
  const session = getSession()
  const membership = session?.user.memberships[0]
  const isAdmin = membership?.role === 'Admin' || membership?.role === 'Superintendente'
  const [tab, setTab] = useState<Tab>('visao')
  const [message, setMessage] = useState('')
  const [loading, setLoading] = useState(false)
  const [dashboard, setDashboard] = useState<Dashboard | null>(null)
  const [users, setUsers] = useState<AdminUser[]>([])
  const [classes, setClasses] = useState<ClassItem[]>([])
  const [students, setStudents] = useState<StudentItem[]>([])
  const [lessons, setLessons] = useState<LessonItem[]>([])
  const [quizzes, setQuizzes] = useState<QuizItem[]>([])
  const [rewards, setRewards] = useState<RewardItem[]>([])

  const [churchName, setChurchName] = useState('')
  const [churchSlug, setChurchSlug] = useState('')
  const [churchInviteCode, setChurchInviteCode] = useState('')
  const [className, setClassName] = useState('')
  const [classAge, setClassAge] = useState('')
  const [classTheme, setClassTheme] = useState('')
  const [studentName, setStudentName] = useState('')
  const [selectedClass, setSelectedClass] = useState('')
  const [lessonTitle, setLessonTitle] = useState('')
  const [lessonDate, setLessonDate] = useState('')
  const [lessonBible, setLessonBible] = useState('')
  const [lessonSummary, setLessonSummary] = useState('')
  const [lessonChallenge, setLessonChallenge] = useState('')
  const [quizTitle, setQuizTitle] = useState('')
  const [quizLessonId, setQuizLessonId] = useState('')
  const [rewardName, setRewardName] = useState('')
  const [rewardDescription, setRewardDescription] = useState('')
  const [rewardCost, setRewardCost] = useState('100')
  const [rewardStock, setRewardStock] = useState('10')
  const [userName, setUserName] = useState('')
  const [userEmail, setUserEmail] = useState('')
  const [userPassword, setUserPassword] = useState('')
  const [userRole, setUserRole] = useState('Student')

  async function loadAll() {
    setLoading(true)
    setMessage('')
    try {
      const [dashboardValue, usersValue, classesValue, studentsValue, lessonsValue, quizzesValue, rewardsValue, churchValue] = await Promise.all([
        apiRequest<Dashboard>('/api/v1/admin/dashboard'),
        apiRequest<AdminUser[]>('/api/v1/admin/users'),
        apiRequest<ClassItem[]>('/api/v1/classes'),
        apiRequest<StudentItem[]>('/api/v1/students'),
        apiRequest<LessonItem[]>('/api/v1/lessons'),
        apiRequest<QuizItem[]>('/api/v1/quizzes'),
        apiRequest<RewardItem[]>('/api/v1/rewards'),
        apiRequest<{ name: string; slug: string; inviteCode: string }>('/api/v1/admin/church')
      ])
      setDashboard(dashboardValue)
      setUsers(usersValue)
      setClasses(classesValue)
      setStudents(studentsValue)
      setLessons(lessonsValue)
      setQuizzes(quizzesValue)
      setRewards(rewardsValue)
      setChurchName(churchValue.name)
      setChurchSlug(churchValue.slug)
      setChurchInviteCode(churchValue.inviteCode)
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Não foi possível carregar a área administrativa.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    if (isAdmin) void loadAll()
  }, [isAdmin])

  if (!session) return <Navigate to="/login" replace />
  if (!isAdmin) return <Navigate to="/inicio-aluno" replace />

  async function saveChurch(event: FormEvent) {
    event.preventDefault()
    setLoading(true)
    try {
      await apiRequest('/api/v1/admin/church', {
        method: 'PUT',
        body: JSON.stringify({ name: churchName, slug: churchSlug, inviteCode: churchInviteCode })
      })
      setMessage('Dados da igreja atualizados.')
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao atualizar a igreja.')
    } finally {
      setLoading(false)
    }
  }

  async function createUser(event: FormEvent) {
    event.preventDefault()
    setLoading(true)
    try {
      await apiRequest('/api/v1/admin/users', {
        method: 'POST',
        body: JSON.stringify({ displayName: userName, email: userEmail, password: userPassword, role: userRole })
      })
      setUserName('')
      setUserEmail('')
      setUserPassword('')
      setMessage('Usuário criado.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar usuário.')
    } finally {
      setLoading(false)
    }
  }

  async function updateUserRole(userId: string, role: string) {
    try {
      await apiRequest(`/api/v1/admin/users/${userId}/role`, { method: 'PUT', body: JSON.stringify({ role }) })
      setMessage('Perfil atualizado.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao atualizar perfil.')
    }
  }

  async function updateUserStatus(user: AdminUser) {
    try {
      await apiRequest(`/api/v1/admin/users/${user.id}/status`, { method: 'PUT', body: JSON.stringify({ isActive: !user.isActive }) })
      setMessage(user.isActive ? 'Usuário desativado.' : 'Usuário reativado.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao alterar usuário.')
    }
  }

  async function createClass(event: FormEvent) {
    event.preventDefault()
    try {
      await apiRequest('/api/v1/classes', { method: 'POST', body: JSON.stringify({ name: className, ageRange: classAge || null, theme: classTheme || null }) })
      setClassName('')
      setClassAge('')
      setClassTheme('')
      setMessage('Turma criada.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar turma.')
    }
  }

  async function deactivateClass(item: ClassItem) {
    try {
      await apiRequest(`/api/v1/classes/${item.id}`, { method: 'DELETE' })
      setMessage('Turma desativada.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao desativar turma.')
    }
  }

  async function createStudent(event: FormEvent) {
    event.preventDefault()
    try {
      await apiRequest('/api/v1/students', { method: 'POST', body: JSON.stringify({ displayName: studentName, isVisitor: false, classId: selectedClass || null, userId: null }) })
      setStudentName('')
      setMessage('Aluno criado.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar aluno.')
    }
  }

  async function createLesson(event: FormEvent) {
    event.preventDefault()
    try {
      await apiRequest('/api/v1/lessons', { method: 'POST', body: JSON.stringify({ title: lessonTitle, lessonDate, bibleReference: lessonBible, summary: lessonSummary, practicalChallenge: lessonChallenge }) })
      setLessonTitle('')
      setLessonDate('')
      setLessonBible('')
      setLessonSummary('')
      setLessonChallenge('')
      setMessage('Lição criada.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar lição.')
    }
  }

  async function createQuiz(event: FormEvent) {
    event.preventDefault()
    if (!quizLessonId) {
      setMessage('Selecione uma lição.')
      return
    }
    try {
      await apiRequest('/api/v1/quizzes', {
        method: 'POST',
        body: JSON.stringify({
          lessonId: quizLessonId,
          title: quizTitle,
          questions: [{
            prompt: 'Pergunta inicial',
            options: ['Opção A', 'Opção B'],
            correctOptionIndex: 0,
            feedback: 'Feedback bíblico',
            bibleReference: 'Referência bíblica',
            points: 20
          }]
        })
      })
      setQuizTitle('')
      setQuizLessonId('')
      setMessage('Quiz criado com a pergunta inicial.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar quiz.')
    }
  }

  async function createReward(event: FormEvent) {
    event.preventDefault()
    try {
      await apiRequest('/api/v1/rewards', {
        method: 'POST',
        body: JSON.stringify({ name: rewardName, description: rewardDescription || null, xpCost: Number(rewardCost), stock: Number(rewardStock) })
      })
      setRewardName('')
      setRewardDescription('')
      setMessage('Recompensa criada.')
      await loadAll()
    } catch (failure) {
      setMessage(failure instanceof Error ? failure.message : 'Erro ao criar recompensa.')
    }
  }

  const tabs: Array<[Tab, string]> = [
    ['visao', 'Visão geral'], ['igreja', 'Igreja'], ['usuarios', 'Usuários'],
    ['turmas', 'Turmas'], ['alunos', 'Alunos'], ['licoes', 'Lições'],
    ['quizzes', 'Quizzes'], ['recompensas', 'Recompensas']
  ]

  return (
    <main className="mx-auto min-h-dvh max-w-5xl bg-slate-50 px-4 pb-10 pt-6 text-slate-900">
      <header className="flex items-start justify-between gap-3">
        <div>
          <p className="text-sm font-semibold text-indigo-700">Área administrativa</p>
          <h1 className="mt-1 text-2xl font-bold">Painel da igreja</h1>
        </div>
        <Link to="/perfil-e-loja" className="min-h-11 rounded-md border border-slate-200 bg-white px-3 py-3 text-sm font-semibold">Perfil</Link>
      </header>

      <nav aria-label="Seções administrativas" className="mt-5 flex gap-2 overflow-x-auto pb-2">
        {tabs.map(([value, label]) => (
          <button key={value} type="button" onClick={() => setTab(value)} aria-current={tab === value ? 'page' : undefined} className={`min-h-11 shrink-0 rounded-full px-4 text-sm font-semibold ${tab === value ? 'bg-indigo-700 text-white' : 'border border-slate-200 bg-white text-slate-600'}`}>
            {label}
          </button>
        ))}
      </nav>

      {message && <p role="status" className="mt-3 rounded-md bg-indigo-50 p-3 text-sm text-indigo-800">{message}</p>}
      {loading && <p className="mt-3 text-sm text-slate-500">Carregando...</p>}

      {tab === 'visao' && dashboard && (
        <section className="mt-4 grid grid-cols-2 gap-3 md:grid-cols-4">
          {[
            ['Usuários', dashboard.users], ['Turmas', dashboard.classes], ['Alunos', dashboard.students],
            ['Lições', dashboard.lessons], ['Quizzes', dashboard.quizzes], ['Mural', dashboard.prayerPosts],
            ['Recompensas', dashboard.rewards], ['Pastoral', dashboard.pastoralFollowUps]
          ].map(([label, value]) => (
            <article key={String(label)} className="rounded-lg border border-slate-200 bg-white p-4">
              <strong className="text-2xl text-indigo-700">{value}</strong>
              <p className="mt-1 text-sm text-slate-500">{label}</p>
            </article>
          ))}
        </section>
      )}

      {tab === 'igreja' && (
        <form onSubmit={saveChurch} className="mt-4 grid gap-3 rounded-lg border border-slate-200 bg-white p-4">
          <label className="text-sm font-semibold">Nome<input value={churchName} onChange={event => setChurchName(event.target.value)} required className="mt-2 h-11 w-full rounded-md border border-slate-300 px-3" /></label>
          <label className="text-sm font-semibold">Slug<input value={churchSlug} onChange={event => setChurchSlug(event.target.value)} required className="mt-2 h-11 w-full rounded-md border border-slate-300 px-3" /></label>
          <label className="text-sm font-semibold">Código de convite<input value={churchInviteCode} onChange={event => setChurchInviteCode(event.target.value)} required className="mt-2 h-11 w-full rounded-md border border-slate-300 px-3" /></label>
          <button type="submit" className="h-11 rounded-md bg-indigo-700 px-4 font-semibold text-white">Salvar igreja</button>
        </form>
      )}

      {tab === 'usuarios' && (
        <section className="mt-4 grid gap-4">
          <form onSubmit={createUser} className="grid gap-3 rounded-lg border border-slate-200 bg-white p-4">
            <h2 className="font-bold">Novo usuário</h2>
            <input value={userName} onChange={event => setUserName(event.target.value)} required placeholder="Nome completo" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={userEmail} onChange={event => setUserEmail(event.target.value)} required type="email" placeholder="Email" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={userPassword} onChange={event => setUserPassword(event.target.value)} required type="password" minLength={10} placeholder="Senha temporária" className="h-11 rounded-md border border-slate-300 px-3" />
            <select value={userRole} onChange={event => setUserRole(event.target.value)} className="h-11 rounded-md border border-slate-300 bg-white px-3">
              <option value="Student">Aluno</option>
              <option value="Teacher">Professor</option>
              <option value="Pastor">Pastor</option>
              <option value="Admin">Administrador</option>
              <option value="Superintendente">Superintendente EBD</option>
            </select>
            <button type="submit" className="h-11 rounded-md bg-indigo-700 px-4 font-semibold text-white">Criar usuário</button>
          </form>
          <div className="grid gap-2">
            {users.map(user => (
              <article key={user.id} className="rounded-lg border border-slate-200 bg-white p-4">
                <div className="flex items-start justify-between gap-3">
                  <div><strong>{user.displayName}</strong><p className="text-sm text-slate-500">{user.email}</p></div>
                  <span className={`rounded-full px-2 py-1 text-xs ${user.isActive ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>{user.isActive ? 'Ativo' : 'Inativo'}</span>
                </div>
                <div className="mt-3 flex gap-2">
                  <select value={user.role} onChange={event => void updateUserRole(user.id, event.target.value)} className="h-11 flex-1 rounded-md border border-slate-300 bg-white px-3">
                    {['Student', 'Teacher', 'Pastor', 'Admin', 'Superintendente'].map(role => <option key={role} value={role}>{role}</option>)}
                  </select>
                  <button type="button" onClick={() => void updateUserStatus(user)} className="h-11 rounded-md border border-slate-300 px-3 text-sm font-semibold">{user.isActive ? 'Desativar' : 'Ativar'}</button>
                </div>
              </article>
            ))}
          </div>
        </section>
      )}

      {tab === 'turmas' && (
        <section className="mt-4 grid gap-3">
          <form onSubmit={createClass} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-4">
            <input value={className} onChange={event => setClassName(event.target.value)} required placeholder="Nome da turma" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={classAge} onChange={event => setClassAge(event.target.value)} placeholder="Faixa etária" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={classTheme} onChange={event => setClassTheme(event.target.value)} placeholder="Tema" className="h-11 rounded-md border border-slate-300 px-3" />
            <button type="submit" className="h-11 rounded-md bg-indigo-700 font-semibold text-white">Criar turma</button>
          </form>
          {classes.map(item => (
            <article key={item.id} className="flex items-center justify-between rounded-lg border border-slate-200 bg-white p-4">
              <div><strong>{item.name}</strong><p className="text-sm text-slate-500">{item.ageRange || 'Faixa não definida'} • {item.theme || 'Sem tema'}</p></div>
              {item.isActive && <button type="button" onClick={() => void deactivateClass(item)} className="h-11 rounded-md border border-red-200 px-3 text-sm font-semibold text-red-700">Desativar</button>}
            </article>
          ))}
        </section>
      )}

      {tab === 'alunos' && (
        <section className="mt-4 grid gap-3">
          <form onSubmit={createStudent} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-4">
            <input value={studentName} onChange={event => setStudentName(event.target.value)} required placeholder="Nome do aluno" className="h-11 rounded-md border border-slate-300 px-3" />
            <select value={selectedClass} onChange={event => setSelectedClass(event.target.value)} className="h-11 rounded-md border border-slate-300 bg-white px-3">
              <option value="">Sem turma</option>
              {classes.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}
            </select>
            <button type="submit" className="h-11 rounded-md bg-indigo-700 font-semibold text-white">Criar aluno</button>
          </form>
          {students.map(student => (
            <article key={student.id} className="rounded-lg border border-slate-200 bg-white p-4"><strong>{student.displayName}</strong>{student.isVisitor && <span className="ml-2 text-xs text-amber-700">Visitante</span>}</article>
          ))}
        </section>
      )}

      {tab === 'licoes' && (
        <section className="mt-4 grid gap-3">
          <form onSubmit={createLesson} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-4">
            <input value={lessonTitle} onChange={event => setLessonTitle(event.target.value)} required placeholder="Título" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={lessonDate} onChange={event => setLessonDate(event.target.value)} required type="date" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={lessonBible} onChange={event => setLessonBible(event.target.value)} placeholder="Referência bíblica" className="h-11 rounded-md border border-slate-300 px-3" />
            <textarea value={lessonSummary} onChange={event => setLessonSummary(event.target.value)} required rows={3} placeholder="Resumo" className="rounded-md border border-slate-300 p-3" />
            <textarea value={lessonChallenge} onChange={event => setLessonChallenge(event.target.value)} required rows={2} placeholder="Desafio prático" className="rounded-md border border-slate-300 p-3" />
            <button type="submit" className="h-11 rounded-md bg-indigo-700 font-semibold text-white">Criar lição</button>
          </form>
          {lessons.map(lesson => (
            <article key={lesson.id} className="rounded-lg border border-slate-200 bg-white p-4"><p className="text-xs text-indigo-700">{lesson.lessonDate} • {lesson.bibleReference}</p><strong>{lesson.title}</strong><p className="mt-2 text-sm text-slate-600">{lesson.summary}</p></article>
          ))}
        </section>
      )}

      {tab === 'quizzes' && (
        <section className="mt-4 grid gap-3">
          <form onSubmit={createQuiz} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-4">
            <select value={quizLessonId} onChange={event => setQuizLessonId(event.target.value)} required className="h-11 rounded-md border border-slate-300 bg-white px-3">
              <option value="">Selecione uma lição</option>
              {lessons.map(lesson => <option key={lesson.id} value={lesson.id}>{lesson.title}</option>)}
            </select>
            <input value={quizTitle} onChange={event => setQuizTitle(event.target.value)} required placeholder="Título do quiz" className="h-11 rounded-md border border-slate-300 px-3" />
            <button type="submit" className="h-11 rounded-md bg-indigo-700 font-semibold text-white">Criar quiz</button>
          </form>
          {quizzes.map(quiz => <article key={quiz.id} className="rounded-lg border border-slate-200 bg-white p-4"><strong>{quiz.title}</strong></article>)}
        </section>
      )}

      {tab === 'recompensas' && (
        <section className="mt-4 grid gap-3">
          <form onSubmit={createReward} className="grid gap-2 rounded-lg border border-slate-200 bg-white p-4">
            <input value={rewardName} onChange={event => setRewardName(event.target.value)} required placeholder="Nome da recompensa" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={rewardDescription} onChange={event => setRewardDescription(event.target.value)} placeholder="Descrição" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={rewardCost} onChange={event => setRewardCost(event.target.value)} required type="number" min="1" placeholder="Custo XP" className="h-11 rounded-md border border-slate-300 px-3" />
            <input value={rewardStock} onChange={event => setRewardStock(event.target.value)} required type="number" min="0" placeholder="Estoque" className="h-11 rounded-md border border-slate-300 px-3" />
            <button type="submit" className="h-11 rounded-md bg-indigo-700 font-semibold text-white">Criar recompensa</button>
          </form>
          {rewards.map(reward => <article key={reward.id} className="rounded-lg border border-slate-200 bg-white p-4"><strong>{reward.name}</strong><p className="text-sm text-slate-500">{reward.xpCost} XP • estoque {reward.stock}</p></article>)}
        </section>
      )}
    </main>
  )
}
