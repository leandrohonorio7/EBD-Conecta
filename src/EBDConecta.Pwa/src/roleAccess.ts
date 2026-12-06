export type AppRole = 'Student' | 'Teacher' | 'Admin' | 'Pastor' | 'Superintendente' | 'SystemAdmin'

export function getPostLoginRoute(role: AppRole) {
  if (role === 'Admin' || role === 'Superintendente') return '/admin'
  if (role === 'Pastor') return '/cuidado-pastoral'
  if (role === 'Teacher') return '/chamada-professor'
  return '/inicio-aluno'
}

export function canAccessAdmin(role?: AppRole) {
  return role === 'Admin' || role === 'Superintendente'
}

export function canTeach(role?: AppRole) {
  return role === 'Teacher' || role === 'Admin' || role === 'Superintendente'
}
