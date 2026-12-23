import { useCallback, useEffect, useMemo, useState } from 'react'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { CartContext } from './context'

/** Öğrencinin sepeti; menüdeki sayaç, kurs sayfası ve sepet ekranı aynı veriyi kullanır. */
export function CartProvider({ children }) {
  const { user, isStudent } = useAuth()
  const [stored, setStored] = useState({ userId: null, cart: null, error: '' })
  const userId = isStudent ? user.id : null

  const reload = useCallback(
    () => (userId
      ? api('/cart')
        .then((cart) => setStored({ userId, cart, error: '' }))
        .catch((err) => setStored({ userId, cart: null, error: err.message }))
      : Promise.resolve()),
    [userId],
  )

  useEffect(() => { reload() }, [reload])

  const add = useCallback(async (courseId) => {
    const cart = await api('/cart', { method: 'POST', body: { courseId } })
    setStored({ userId, cart, error: '' })
  }, [userId])

  const remove = useCallback(async (courseId) => {
    await api(`/cart/${courseId}`, { method: 'DELETE' })
    await reload()
  }, [reload])

  const checkout = useCallback(async () => {
    const order = await api('/cart/checkout', { method: 'POST' })
    await reload()
    return order
  }, [reload])

  // Kullanıcı değiştiyse önceki kullanıcının sepeti gösterilmez.
  const current = stored.userId === userId ? stored : { cart: null, error: '' }
  const value = useMemo(
    () => ({ cart: current.cart, error: current.error, count: current.cart?.items.length ?? 0, add, remove, checkout }),
    [current.cart, current.error, add, remove, checkout],
  )
  return <CartContext.Provider value={value}>{children}</CartContext.Provider>
}
