import { useEffect, useRef, useState, type MouseEvent } from 'react'
import { Heart, X } from 'lucide-react'
import { getApiBaseUrl } from './auth'
import {
  filterParticipants,
  formatRelativeTime,
  getInitials,
  getReactionCounts,
  type ReactionFilter,
  type ReactionParticipant
} from './reactionInteractions'

type ReactionModalProps = {
  isOpen: boolean
  postName: string
  isAnonymous: boolean
  likeCount: number
  prayingCount: number
  participants: ReactionParticipant[]
  loading: boolean
  error: string
  onClose: () => void
  onRetry: () => void
}

export function ReactionModal({
  isOpen,
  postName,
  isAnonymous,
  likeCount,
  prayingCount,
  participants,
  loading,
  error,
  onClose,
  onRetry
}: ReactionModalProps) {
  const [filter, setFilter] = useState<ReactionFilter>('all')
  const closeButtonRef = useRef<HTMLButtonElement>(null)
  const previousFocusRef = useRef<HTMLElement | null>(null)
  const participantCounts = getReactionCounts(participants)
  const counts = isAnonymous
    ? { all: likeCount + prayingCount, praying: prayingCount, like: likeCount }
    : participantCounts
  const visibleParticipants = filterParticipants(participants, filter)

  useEffect(() => {
    if (!isOpen) return
    previousFocusRef.current = document.activeElement instanceof HTMLElement
      ? document.activeElement
      : null
    document.body.style.overflow = 'hidden'
    closeButtonRef.current?.focus()

    function handleKeyDown(event: KeyboardEvent) {
      if (event.key === 'Escape') onClose()
    }
    window.addEventListener('keydown', handleKeyDown)
    return () => {
      document.body.style.overflow = ''
      window.removeEventListener('keydown', handleKeyDown)
      previousFocusRef.current?.focus()
    }
  }, [isOpen, onClose])

  if (!isOpen) return null

  function closeFromBackdrop(event: MouseEvent<HTMLDivElement>) {
    if (event.target === event.currentTarget) onClose()
  }

  const filterButtonClass = (value: ReactionFilter) =>
    `inline-flex min-h-10 items-center gap-1.5 rounded-full border px-3.5 text-sm font-semibold tabular-nums ${
      filter === value
        ? 'border-indigo-300 bg-indigo-100 text-indigo-800'
        : 'border-slate-200 bg-slate-100 text-slate-600'
    }`

  return (
    <div
      className="fixed inset-0 z-50 flex items-end justify-center bg-slate-950/55"
      role="presentation"
      onMouseDown={closeFromBackdrop}
    >
      <section
        role="dialog"
        aria-modal="true"
        aria-labelledby="reaction-modal-title"
        className="mx-auto max-h-[78dvh] w-full max-w-md overflow-y-auto rounded-t-2xl bg-white pb-[max(20px,env(safe-area-inset-bottom))]"
      >
        <div className="flex justify-center pb-1 pt-3" aria-hidden="true">
          <span className="h-1 w-10 rounded-full bg-slate-300" />
        </div>
        <header className="border-b border-slate-200 px-4 pb-3 pt-2">
          <div className="flex items-start justify-between gap-3">
            <div>
              <h1 id="reaction-modal-title" className="text-lg font-bold tabular-nums">
                {counts.all} {counts.all === 1 ? 'reação' : 'reações'}
              </h1>
              <p className="mt-0.5 text-xs text-slate-500">Pedido de {postName}</p>
            </div>
            <button
              ref={closeButtonRef}
              type="button"
              onClick={onClose}
              aria-label="Fechar lista de reações"
              className="flex h-11 w-11 shrink-0 items-center justify-center rounded-full bg-slate-100 text-slate-700"
            >
              <X size={20} />
            </button>
          </div>
          {!isAnonymous && (
            <div role="tablist" aria-label="Filtrar por reação" className="mt-3 flex flex-wrap gap-2">
              <button type="button" role="tab" aria-selected={filter === 'all'} onClick={() => setFilter('all')} className={filterButtonClass('all')}>
                Todas <span>{counts.all}</span>
              </button>
              <button type="button" role="tab" aria-label={`Em oração ${counts.praying}`} aria-selected={filter === 'praying'} onClick={() => setFilter('praying')} className={filterButtonClass('praying')}>
                <span aria-hidden="true">🙏</span> <span>{counts.praying}</span>
              </button>
              <button type="button" role="tab" aria-label={`Curtir ${counts.like}`} aria-selected={filter === 'like'} onClick={() => setFilter('like')} className={filterButtonClass('like')}>
                <Heart size={16} fill="currentColor" aria-hidden="true" /> <span>{counts.like}</span>
              </button>
            </div>
          )}
        </header>

        {loading ? (
          <div className="px-4 py-5" role="status">Carregando reações...</div>
        ) : error ? (
          <div className="px-4 py-5">
            <p className="text-sm text-red-700">{error}</p>
            <button type="button" onClick={onRetry} className="mt-3 h-11 rounded-md border border-slate-200 px-4 text-sm font-semibold">Tentar novamente</button>
          </div>
        ) : isAnonymous ? (
          <p className="px-4 py-5 text-sm text-slate-500">As reações deste pedido anônimo são protegidas.</p>
        ) : visibleParticipants.length === 0 ? (
          <p className="px-4 py-5 text-sm text-slate-500">Nenhuma pessoa nesta reação ainda.</p>
        ) : (
          <ul className="divide-y divide-slate-100 px-4">
            {visibleParticipants.map(participant => (
              <li key={participant.userId} className="flex items-center justify-between gap-3 py-3">
                <div className="flex min-w-0 items-center gap-3">
                  {participant.photoUrl ? (
                    <img src={`${getApiBaseUrl()}${participant.photoUrl}`} alt="" className="h-11 w-11 shrink-0 rounded-full object-cover" />
                  ) : (
                    <div className="flex h-11 w-11 shrink-0 items-center justify-center rounded-full bg-indigo-100 text-sm font-bold text-indigo-700" aria-hidden="true">
                      {getInitials(participant.displayName)}
                    </div>
                  )}
                  <div className="min-w-0">
                    <p className="truncate text-sm font-bold">{participant.displayName}</p>
                    <p className="text-xs text-slate-500">
                      {participant.type === 1 ? 'Em oração' : 'Amém'} • {formatRelativeTime(participant.createdAt)}
                    </p>
                  </div>
                </div>
                <span className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-full ${participant.type === 1 ? 'bg-indigo-100 text-indigo-700' : 'bg-rose-100 text-rose-700'}`} aria-label={participant.type === 1 ? 'Em oração' : 'Amém'}>
                  {participant.type === 1 ? <span aria-hidden="true">🙏</span> : <Heart size={18} fill="currentColor" aria-hidden="true" />}
                </span>
              </li>
            ))}
          </ul>
        )}
      </section>
    </div>
  )
}
