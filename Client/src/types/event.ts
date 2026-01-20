export interface Event {
  title: string
  start: Date | undefined
  end: Date | undefined
  treatment: string
  specialism: string
  appointmentId?: number
}
