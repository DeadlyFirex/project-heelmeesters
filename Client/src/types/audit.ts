// @/types/audit.ts
import type { AuditTypeEnum } from '@/types/enums'

export interface AuditDto {
  id: number
  createdAt: string
  typeEnum: AuditTypeEnum
  details: string
}
