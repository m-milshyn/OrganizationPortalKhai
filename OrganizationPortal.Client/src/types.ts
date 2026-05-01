export type UserProfile = {
  id: number
  username: string
  email: string
  role: string
  departmentId: number | null
  employeeId: number | null
}

export type Department = {
  id: number
  name: string
  budget: number
  createdDate: string
  isActive: boolean
  description: string | null
  location: string | null
  lastModifiedDate: string | null
}

export type Employee = {
  id: number
  firstName: string
  lastName: string
  email: string
  salary: number
  hireDate: string
  departmentId: number | null
  departmentName: string | null
  positionId: number | null
  positionTitle: string | null
  phoneNumber: string | null
  lastPromotionDate: string | null
}

export type Position = {
  id: number
  title: string
  description: string | null
  minSalary: number
  maxSalary: number
  createdDate: string
  isActive: boolean
}

export type Project = {
  id: number
  name: string
  description: string | null
  budget: number
  startDate: string
  endDate: string | null
  status: string
  departmentId: number | null
  departmentName: string | null
  createdDate: string
}

export type ProjectTask = {
  id: number
  title: string
  description: string | null
  priority: string
  status: string
  createdDate: string
  startDate: string | null
  dueDate: string | null
  completedDate: string | null
  projectId: number
  projectName: string
  assignedEmployeeId: number | null
  assignedEmployeeName: string | null
}

export type DepartmentWorkload = {
  departmentId: number
  departmentName: string
  totalTasks: number
  completedTasks: number
  inProgressTasks: number
}
