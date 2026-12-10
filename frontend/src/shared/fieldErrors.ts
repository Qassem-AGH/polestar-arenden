// API:t skickar felen med fältets namn i C#, till exempel "Vin" eller "ApprovedAmount".
// Här hittar vi felet för ett fält oavsett stora och små bokstäver.
export function firstError(fieldErrors: Record<string, string[]>, field: string): string | undefined {
  const key = Object.keys(fieldErrors).find((name) => name.toLowerCase() === field.toLowerCase())
  return key ? fieldErrors[key][0] : undefined
}
