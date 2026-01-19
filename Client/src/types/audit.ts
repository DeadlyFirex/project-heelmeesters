import type { AuditTypeEnum } from '@/types/enums'

export interface Audit {
  id: number
  createdAt: string
  typeEnum: AuditTypeEnum
  details: string
}
