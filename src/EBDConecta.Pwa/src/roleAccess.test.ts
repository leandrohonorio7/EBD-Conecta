import { describe, expect, it } from 'vitest'
import { canAccessAdmin, canTeach, getPostLoginRoute } from './roleAccess'

describe('role access', () => {
  it('routes each role to the correct area', () => {
    expect(getPostLoginRoute('Superintendente')).toBe('/admin')
    expect(getPostLoginRoute('Admin')).toBe('/admin')
    expect(getPostLoginRoute('Pastor')).toBe('/cuidado-pastoral')
    expect(getPostLoginRoute('Teacher')).toBe('/chamada-professor')
    expect(getPostLoginRoute('Student')).toBe('/inicio-aluno')
  })

  it('allows only Admin and Superintendente in the administrative area', () => {
    expect(canAccessAdmin('Superintendente')).toBe(true)
    expect(canAccessAdmin('Admin')).toBe(true)
    expect(canAccessAdmin('Pastor')).toBe(false)
    expect(canAccessAdmin('Student')).toBe(false)
  })

  it('allows teaching actions for Teacher, Admin and Superintendente', () => {
    expect(canTeach('Teacher')).toBe(true)
    expect(canTeach('Admin')).toBe(true)
    expect(canTeach('Superintendente')).toBe(true)
    expect(canTeach('Pastor')).toBe(false)
  })
})
