// @/types/audit.ts
import type { AuditTypeEnum } from '@/types/enums'

export interface AuditDto {
  id: number
  userId?: number | null
  createdAt: string
  typeEnum: AuditTypeEnum
  details: string
}
