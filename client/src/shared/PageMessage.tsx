import { useEffect, useRef } from 'react'
import { Alert } from 'react-bootstrap'

// A success or error message shown at the top of a page after an action,
// like _FeedbackMessages in Subapp 1. A new message replaces the previous one.
export type PageMessageState = {
  variant: 'success' | 'danger'
  text: string
} | null

const PageMessage = ({ message }: { message: PageMessageState }) => {
  const messageRef = useRef<HTMLDivElement>(null)

  // The page does not reload in the SPA, so move focus to the message
  // to make screen readers announce it.
  useEffect(() => {
    if (message) messageRef.current?.focus()
  }, [message])

  if (!message) return null

  return (
    <Alert
      ref={messageRef}
      tabIndex={-1}
      variant={message.variant}
      role={message.variant === 'danger' ? 'alert' : 'status'}
    >
      {message.text}
    </Alert>
  )
}

export default PageMessage
