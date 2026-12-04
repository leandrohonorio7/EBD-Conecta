import { describe, expect, it } from 'vitest'
import {
  filterParticipants,
  formatRelativeTime,
  getInitials,
  getReactionCounts,
  type ReactionParticipant
} from './reactionInteractions'

const participants: ReactionParticipant[] = [
  { userId: '1', displayName: 'Lucas Silva', type: 1, createdAt: '2026-12-04T17:00:00Z' },
  { userId: '2', displayName: 'Maria Professora', type: 0, createdAt: '2026-12-04T16:30:00Z' },
  { userId: '3', displayName: 'Beatriz Costa', type: 1, createdAt: '2026-12-04T16:00:00Z' }
]

describe('reaction interactions', () => {
  it('filters all, praying and like reactions', () => {
    expect(filterParticipants(participants, 'all')).toHaveLength(3)
    expect(filterParticipants(participants, 'praying')).toHaveLength(2)
    expect(filterParticipants(participants, 'like')).toHaveLength(1)
  })

  it('calculates reaction counts', () => {
    expect(getReactionCounts(participants)).toEqual({ all: 3, praying: 2, like: 1 })
  })

  it('creates initials for names and empty values', () => {
    expect(getInitials('Lucas Silva')).toBe('LS')
    expect(getInitials(' Ana ')).toBe('A')
    expect(getInitials('   ')).toBe('?')
  })

  it('formats relative time in Portuguese', () => {
    const now = new Date('2026-12-04T18:00:00Z')
    expect(formatRelativeTime('2026-12-04T17:59:30Z', now)).toBe('Agora')
    expect(formatRelativeTime('2026-12-04T17:30:00Z', now)).toBe('Há 30 min')
    expect(formatRelativeTime('2026-12-04T16:00:00Z', now)).toBe('Há 2 h')
    expect(formatRelativeTime('2026-12-03T18:00:00Z', now)).toBe('Há 1 dia')
  })
})
