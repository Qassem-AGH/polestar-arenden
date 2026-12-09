type PlaceholderPageProps = {
  title: string
}

// Tillfällig sida tills vyn är byggd.
export function PlaceholderPage({ title }: PlaceholderPageProps) {
  return (
    <section>
      <h1>{title}</h1>
      <p className="subtitle">Vyn byggs i nästa steg.</p>
    </section>
  )
}
