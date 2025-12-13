import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

export interface StudentAttendanceDto {
  id: string;
  studentId: string;
  studentName: string;
  branchId: string;
  branchName: string;
  date: string;
  checkInTime: string | null;
  checkOutTime: string | null;
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  reason: string | null;
  classId: string | null;
  className: string | null;
  levelId: string | null;
  levelName: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface CreateStudentAttendanceDto {
  studentId: string;
  date: string;
  checkInTime?: string | null;
  checkOutTime?: string | null;
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  reason?: string | null;
  branchId: string;
}

export interface UpdateStudentAttendanceDto {
  checkInTime?: string | null;
  checkOutTime?: string | null;
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  reason?: string | null;
}

export interface BulkAttendanceDto {
  date: string;
  branchId: string;
  classId?: string | null;
  levelId?: string | null;
  entries: StudentAttendanceEntry[];
}

export interface StudentAttendanceEntry {
  studentId: string;
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  checkInTime?: string | null;
  checkOutTime?: string | null;
  reason?: string | null;
}

export interface GetStudentAttendanceParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  studentId?: string;
  classId?: string;
  levelId?: string;
  date?: string;
  fromDate?: string;
  toDate?: string;
  status?: 'Present' | 'Absent' | 'Late' | 'Excused';
  searchTerm?: string;
}

export class StudentAttendanceService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  async getStudentAttendances(params: GetStudentAttendanceParams): Promise<Result<PagedResult<StudentAttendanceDto>>> {
    const { data } = await this.client.get<Result<PagedResult<StudentAttendanceDto>>>('/api/StudentAttendance', { params });
    return data;
  }

  async getStudentAttendanceById(id: string): Promise<Result<StudentAttendanceDto>> {
    const { data } = await this.client.get<Result<StudentAttendanceDto>>(`/api/StudentAttendance/${id}`);
    return data;
  }

  async createStudentAttendance(dto: CreateStudentAttendanceDto): Promise<Result<StudentAttendanceDto>> {
    const { data } = await this.client.post<Result<StudentAttendanceDto>>('/api/StudentAttendance', dto);
    return data;
  }

  async updateStudentAttendance(id: string, dto: UpdateStudentAttendanceDto): Promise<Result<StudentAttendanceDto>> {
    const { data } = await this.client.put<Result<StudentAttendanceDto>>(`/api/StudentAttendance/${id}`, dto);
    return data;
  }

  async deleteStudentAttendance(id: string): Promise<Result<void>> {
    const { data } = await this.client.delete<Result<void>>(`/api/StudentAttendance/${id}`);
    return data;
  }

  async bulkCreateAttendance(dto: BulkAttendanceDto): Promise<Result<StudentAttendanceDto[]>> {
    const { data } = await this.client.post<Result<StudentAttendanceDto[]>>('/api/StudentAttendance/bulk', dto);
    return data;
  }
}
