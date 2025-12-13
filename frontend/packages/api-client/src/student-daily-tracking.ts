import { ApiClient } from './client';
import type { ApiClientConfig } from './client';
import type { Result, PagedResult } from './types';

// Student Daily Tracking DTOs
export interface StudentDailyTrackingDto {
  id: string;
  studentId: string;
  studentName: string;
  trackingDate: string;
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  checkInTime?: string;
  checkOutTime?: string;
  meals?: string;
  medicine?: string;
  activities?: string;
  toiletVisits?: string;
  mood?: string;
  behavior?: string;
  waterTakenCount: number;
  napTime?: string;
  notes?: string;
  branchId: string;
  branchName: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreateStudentDailyTrackingDto {
  studentId: string;
  trackingDate: string;
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  checkInTime?: string;
  checkOutTime?: string;
  meals?: string;
  medicine?: string;
  activities?: string;
  toiletVisits?: string;
  mood?: string;
  behavior?: string;
  waterTakenCount: number;
  napTime?: string;
  notes?: string;
  branchId: string;
}

export interface UpdateStudentDailyTrackingDto {
  attendanceStatus: 'Present' | 'Absent' | 'Late' | 'Excused';
  checkInTime?: string;
  checkOutTime?: string;
  meals?: string;
  medicine?: string;
  activities?: string;
  toiletVisits?: string;
  mood?: string;
  behavior?: string;
  waterTakenCount: number;
  napTime?: string;
  notes?: string;
}

export interface GetStudentDailyTrackingParams {
  pageNumber?: number;
  pageSize?: number;
  branchId?: string;
  studentId?: string;
  trackingDate?: string;
  searchTerm?: string;
}

export class StudentDailyTrackingService extends ApiClient {
  constructor(config: ApiClientConfig) {
    super(config);
  }

  async getStudentDailyTrackings(
    params: GetStudentDailyTrackingParams
  ): Promise<Result<PagedResult<StudentDailyTrackingDto>>> {
    const { data } = await this.client.get<Result<PagedResult<StudentDailyTrackingDto>>>(
      '/api/student-daily-tracking',
      { params }
    );
    return data;
  }

  async getStudentDailyTrackingById(id: string): Promise<Result<StudentDailyTrackingDto>> {
    const { data } = await this.client.get<Result<StudentDailyTrackingDto>>(
      `/api/student-daily-tracking/${id}`
    );
    return data;
  }

  async createStudentDailyTracking(
    dto: CreateStudentDailyTrackingDto
  ): Promise<Result<StudentDailyTrackingDto>> {
    const { data } = await this.client.post<Result<StudentDailyTrackingDto>>(
      '/api/student-daily-tracking',
      dto
    );
    return data;
  }

  async updateStudentDailyTracking(
    id: string,
    dto: UpdateStudentDailyTrackingDto
  ): Promise<Result<StudentDailyTrackingDto>> {
    const { data } = await this.client.put<Result<StudentDailyTrackingDto>>(
      `/api/student-daily-tracking/${id}`,
      dto
    );
    return data;
  }

  async deleteStudentDailyTracking(id: string): Promise<Result<null>> {
    const { data } = await this.client.delete<Result<null>>(
      `/api/student-daily-tracking/${id}`
    );
    return data;
  }
}
