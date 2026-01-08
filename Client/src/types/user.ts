export enum Gender {
  Male = 0,
  Female = 1,
  Other = 2
}

export interface User {
  id: number
  firstName: string
  lastName: string
  email: string
  gender: Gender
  roles: number[]  // <--- array van rolcodes!
  active: boolean
}
