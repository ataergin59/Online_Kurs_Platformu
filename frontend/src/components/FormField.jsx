import { useId } from 'react'

/** Etiketli form alanı; sunucudan gelen hata mesajlarını alanın altında gösterir. */
export default function FormField({ label, error, hint, as = 'input', children, ...props }) {
  const id = useId()
  const errorId = `${id}-hata`
  const messages = Array.isArray(error) ? error : error ? [error] : []
  const Control = as

  return (
    <div className="field" aria-invalid={messages.length > 0}>
      <label htmlFor={id}>{label}</label>
      <Control id={id} aria-describedby={messages.length ? errorId : undefined} {...props}>
        {children}
      </Control>
      {hint && !messages.length && <p className="field-hint">{hint}</p>}
      {messages.length > 0 && (
        <p id={errorId} className="field-error" role="alert">{messages.join(' ')}</p>
      )}
    </div>
  )
}
