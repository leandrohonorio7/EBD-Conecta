import type { ReactNode } from 'react'
import { BrowserRouter, Link, Navigate, Route, Routes, useLocation } from 'react-router-dom'
import { ArrowRight, BookOpen, House, MessageCircle, UserRound, Users } from 'lucide-react'

const navItems = [
  { path: '/inicio-aluno', label: 'Início', icon: House },
  { path: '/licao-da-semana', label: 'Lições', icon: BookOpen },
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
  return (
    <main className="mx-auto min-h-dvh max-w-md bg-slate-50 px-4 pb-24 pt-6 text-slate-900">
      {eyebrow && <p className="mb-1 text-sm font-semibold text-indigo-700">{eyebrow}</p>}
      <h1 className="text-2xl font-bold tracking-normal">{title}</h1>
      <div className="mt-5">{children}</div>
    </main>
  )
}

function ConnectionPage() {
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

      <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <label className="block text-sm font-semibold" htmlFor="church-code">Código da igreja</label>
        <input id="church-code" defaultValue="EBD-4829" className="mt-2 h-12 w-full rounded-md border border-slate-300 px-4 text-slate-900 outline-none focus:border-indigo-600 focus:ring-2 focus:ring-indigo-100" />
        <Link to="/inicio-aluno" className="mt-4 flex h-12 w-full items-center justify-center gap-2 rounded-md bg-indigo-700 px-5 font-semibold text-white">
          Entrar na minha igreja
          <ArrowRight size={18} />
        </Link>
      </section>

      <footer className="flex justify-center pb-2">
        <Link to="/chamada-professor" className="text-sm font-semibold text-indigo-700">Acesso professor</Link>
      </footer>
    </main>
  )
}

function StudentHome() {
  return (
    <>
      <PageShell title="Olá, Lucas!" eyebrow="Igreja Central • Turma Jovens">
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
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Navigate to="/conexao-igreja" replace />} />
        <Route path="/conexao-igreja" element={<ConnectionPage />} />
        <Route path="/inicio-aluno" element={<StudentHome />} />
        <Route path="/licao-da-semana" element={<RoutedPage title="Lição da semana" description="Conteúdo bíblico integrado e desafio prático da lição." />} />
        <Route path="/quiz-da-licao" element={<RoutedPage title="Quiz da lição" description="Perguntas e feedback bíblico do conteúdo da semana." />} />
        <Route path="/mural-da-turma" element={<RoutedPage title="Mural da turma" description="Pedidos de oração, gratidão e dúvidas da turma." />} />
        <Route path="/perfil-e-loja" element={<RoutedPage title="Perfil e loja" description="Saldo de XP e recompensas disponíveis na igreja." />} />
        <Route path="/modo-familia" element={<RoutedPage title="Modo família" description="Resumo da lição e perguntas para conversar em casa." />} />
        <Route path="/chamada-professor" element={<RoutedPage title="Chamada do professor" description="Presença rápida, visitantes e sincronização offline." />} />
        <Route path="/cuidado-pastoral" element={<RoutedPage title="Cuidado pastoral" description="Alunos ausentes e dúvidas enviadas para acompanhamento." />} />
        <Route path="*" element={<Navigate to="/conexao-igreja" replace />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App
