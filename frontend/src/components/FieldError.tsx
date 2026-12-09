type FieldErrorProps = {
  message?: string
}

// Felet för ett fält i ett formulär. Visas bara när det finns ett fel.
export function FieldError({ message }: FieldErrorProps) {
  if (!message) {
    return null
  }
  return <span className="field-error">{message}</span>
}
