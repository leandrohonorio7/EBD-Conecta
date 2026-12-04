export type ReactionParticipant = {
  userId: string
  displayName: string
  photoUrl?: string | null
  type: number
  createdAt: string
}

export type ReactionFilter = 'all' | 'praying' | 'like'

export function filterParticipants(
  participants: ReactionParticipant[],
  filter: ReactionFilter
) {
  if (filter === 'all') return participants
  const expectedType = filter === 'praying' ? 1 : 0
  return participants.filter(participant => participant.type === expectedType)
}

export function getReactionCounts(participants: ReactionParticipant[]) {
  return {
    all: participants.length,
    praying: participants.filter(participant => participant.type === 1).length,
    like: participants.filter(participant => participant.type === 0).length
  }
}

export function getInitials(displayName: string) {
  const parts = displayName.trim().split(/\s+/).filter(Boolean)
  if (!parts.length) return '?'
  return parts.slice(0, 2).map(part => part[0]?.toUpperCase()).join('')
}

export function formatRelativeTime(createdAt: string, now = new Date()) {
  const created = new Date(createdAt)
  const elapsedMinutes = Math.max(0, Math.floor((now.getTime() - created.getTime()) / 60000))
  if (!Number.isFinite(elapsedMinutes)) return ''
  if (elapsedMinutes < 1) return 'Agora'
  if (elapsedMinutes < 60) return `Há ${elapsedMinutes} min`
  const elapsedHours = Math.floor(elapsedMinutes / 60)
  if (elapsedHours < 24) return `Há ${elapsedHours} h`
  const elapsedDays = Math.floor(elapsedHours / 24)
  return elapsedDays === 1 ? 'Há 1 dia' : `Há ${elapsedDays} dias`
}
