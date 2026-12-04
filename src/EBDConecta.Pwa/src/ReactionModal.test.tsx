import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { ReactionModal } from './ReactionModal'

afterEach(cleanup)

const participants = [
  { userId: '1', displayName: 'Lucas Silva', type: 1, createdAt: '2026-12-04T17:00:00Z' },
  { userId: '2', displayName: 'Maria Professora', type: 0, createdAt: '2026-12-04T16:30:00Z' }
]

describe('ReactionModal', () => {
  it('renders counts and filters participants', () => {
    render(
      <ReactionModal
        isOpen
        postName="Ana Paula"
        isAnonymous={false}
        likeCount={1}
        prayingCount={1}
        participants={participants}
        loading={false}
        error=""
        onClose={vi.fn()}
        onRetry={vi.fn()}
      />
    )

    expect(screen.getByText('2 reações')).toBeTruthy()
    fireEvent.click(screen.getByRole('tab', { name: /Em oração/ }))
    expect(screen.getByText('Lucas Silva')).toBeTruthy()
    expect(screen.queryByText('Maria Professora')).toBeNull()
  })

  it('shows loading and retry states', () => {
    const onRetry = vi.fn()
    const { rerender } = render(
      <ReactionModal isOpen postName="Ana Paula" isAnonymous={false} likeCount={0} prayingCount={0} participants={[]} loading error="" onClose={vi.fn()} onRetry={onRetry} />
    )
    expect(screen.getByRole('status')).toBeTruthy()

    rerender(
      <ReactionModal isOpen postName="Ana Paula" isAnonymous={false} likeCount={0} prayingCount={0} participants={[]} loading={false} error="Falha" onClose={vi.fn()} onRetry={onRetry} />
    )
    fireEvent.click(screen.getByRole('button', { name: 'Tentar novamente' }))
    expect(onRetry).toHaveBeenCalledOnce()
  })

  it('protects anonymous posts and closes with Escape', () => {
    const onClose = vi.fn()
    render(
      <ReactionModal isOpen postName="Público anônimo" isAnonymous likeCount={2} prayingCount={3} participants={[]} loading={false} error="" onClose={onClose} onRetry={vi.fn()} />
    )
    expect(screen.getByText(/reações deste pedido anônimo são protegidas/i)).toBeTruthy()
    fireEvent.keyDown(window, { key: 'Escape' })
    expect(onClose).toHaveBeenCalled()
  })

  it('closes from the close button and backdrop', () => {
    const onClose = vi.fn()
    const { container } = render(
      <ReactionModal isOpen postName="Ana Paula" isAnonymous={false} likeCount={1} prayingCount={1} participants={participants} loading={false} error="" onClose={onClose} onRetry={vi.fn()} />
    )
    fireEvent.click(screen.getByRole('button', { name: 'Fechar lista de reações' }))
    fireEvent.mouseDown(container.firstElementChild as Element)
    expect(onClose).toHaveBeenCalledTimes(2)
  })
})
