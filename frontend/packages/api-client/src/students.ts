import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// ===== DTOs =====

export interface StudentDto {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  dateOfBirth: string;
  gender: string;
  isActive: boolean;
  enrollmentDate?: string;
  withdrawalDate?: string;
  period?: string;
  address?: string;
  branchId: string;
  branchName: string;
  parentId?: string;
  parentName?: string;
  levelId?: string;
  levelName?: string;
  classId?: string;
  className?: string;
  busId?: string;
  busNumber?: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreateStudentDto {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  isActive?: boolean;
  enrollmentDate?: string;
  period?: string;
  address?: string;
  branchId: string;
  parentId?: string;
  levelId?: string;
  classId?: string;
  busId?: string;
}

export interface UpdateStudentDto {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: string;
  isActive: boolean;
  enrollmentDate?: string;
  withdrawalDate?: string;
  period?: string;
  address?: string;
  parentId?: string;
  levelId?: string;
  classId?: string;
  busId?: string;
}

export interface GetStudentsParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  classId?: string;
  levelId?: string;
  parentId?: string;
  gender?: string;
  isActive?: boolean;
  searchTerm?: string;
}

// ===== Service =====

export class StudentService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  async getStudents(params?: GetStudentsParams): Promise<Result<PagedResult<StudentDto>>> {
    const { data } = await this.client.get<Result<PagedResult<StudentDto>>>('/api/students', { params });
    return data;
  }

  async getStudentById(id: string): Promise<Result<StudentDto>> {
    const { data } = await this.client.get<Result<StudentDto>>(`/api/students/${id}`);
    return data;
  }

  async createStudent(dto: CreateStudentDto): Promise<Result<StudentDto>> {
    const { data } = await this.client.post<Result<StudentDto>>('/api/students', dto);
    return data;
  }

  async updateStudent(id: string, dto: UpdateStudentDto): Promise<Result<StudentDto>> {
    const { data } = await this.client.put<Result<StudentDto>>(`/api/students/${id}`, dto);
    return data;
  }

  async deleteStudent(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/students/${id}`);
    return data;
  }
}
