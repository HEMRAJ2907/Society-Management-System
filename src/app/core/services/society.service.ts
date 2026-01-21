import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import { ApiResponse, PagedResult, PaginationParams } from '../models/auth.model';
import { Society, CreateSociety, UpdateSociety, Resident, CreateResident, UpdateResident } from '../models/society.model';

@Injectable({
  providedIn: 'root'
})
export class SocietyService {
  private http = inject(HttpClient);
  private readonly API_URL = `${environment.apiUrl}/societies`;
  
  /**
   * Get all societies with pagination
   */
  getSocieties(params?: PaginationParams): Observable<ApiResponse<PagedResult<Society>>> {
    let httpParams = new HttpParams();
    
    if (params) {
      httpParams = httpParams
        .set('pageNumber', params.pageNumber.toString())
        .set('pageSize', params.pageSize.toString());
      
      if (params.sortBy) {
        httpParams = httpParams.set('sortBy', params.sortBy);
      }
      if (params.sortDescending !== undefined) {
        httpParams = httpParams.set('sortDescending', params.sortDescending.toString());
      }
      if (params.searchTerm) {
        httpParams = httpParams.set('searchTerm', params.searchTerm);
      }
    }
    
    return this.http.get<ApiResponse<PagedResult<Society>>>(this.API_URL, { params: httpParams });
  }
  
  /**
   * Get society by ID
   */
  getSocietyById(id: string): Observable<ApiResponse<Society>> {
    return this.http.get<ApiResponse<Society>>(`${this.API_URL}/${id}`);
  }
  
  /**
   * Get society by code
   */
  getSocietyByCode(code: string): Observable<ApiResponse<Society>> {
    return this.http.get<ApiResponse<Society>>(`${this.API_URL}/code/${code}`);
  }
  
  /**
   * Create new society
   */
  createSociety(society: CreateSociety): Observable<ApiResponse<Society>> {
    return this.http.post<ApiResponse<Society>>(this.API_URL, society);
  }
  
  /**
   * Update society
   */
  updateSociety(id: string, society: UpdateSociety): Observable<ApiResponse<Society>> {
    return this.http.put<ApiResponse<Society>>(`${this.API_URL}/${id}`, society);
  }
  
  /**
   * Delete society
   */
  deleteSociety(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.API_URL}/${id}`);
  }
}

@Injectable({
  providedIn: 'root'
})
export class ResidentService {
  private http = inject(HttpClient);
  private readonly API_URL = `${environment.apiUrl}/residents`;
  
  /**
   * Get all residents with pagination
   */
  getResidents(societyId?: string, params?: PaginationParams): Observable<ApiResponse<PagedResult<Resident>>> {
    let httpParams = new HttpParams();
    
    if (societyId) {
      httpParams = httpParams.set('societyId', societyId);
    }
    
    if (params) {
      httpParams = httpParams
        .set('pageNumber', params.pageNumber.toString())
        .set('pageSize', params.pageSize.toString());
      
      if (params.searchTerm) {
        httpParams = httpParams.set('searchTerm', params.searchTerm);
      }
    }
    
    return this.http.get<ApiResponse<PagedResult<Resident>>>(this.API_URL, { params: httpParams });
  }
  
  /**
   * Get resident by ID
   */
  getResidentById(id: string): Observable<ApiResponse<Resident>> {
    return this.http.get<ApiResponse<Resident>>(`${this.API_URL}/${id}`);
  }
  
  /**
   * Get current user's resident profile
   */
  getCurrentResident(): Observable<ApiResponse<Resident>> {
    return this.http.get<ApiResponse<Resident>>(`${this.API_URL}/me`);
  }
  
  /**
   * Get residents by society
   */
  getResidentsBySociety(societyId: string): Observable<ApiResponse<Resident[]>> {
    return this.http.get<ApiResponse<Resident[]>>(`${this.API_URL}/society/${societyId}`);
  }
  
  /**
   * Get pending resident approvals
   */
  getPendingApprovals(societyId: string): Observable<ApiResponse<Resident[]>> {
    return this.http.get<ApiResponse<Resident[]>>(`${this.API_URL}/pending/${societyId}`);
  }
  
  /**
   * Create new resident
   */
  createResident(resident: CreateResident): Observable<ApiResponse<Resident>> {
    return this.http.post<ApiResponse<Resident>>(this.API_URL, resident);
  }
  
  /**
   * Update resident
   */
  updateResident(id: string, resident: UpdateResident): Observable<ApiResponse<Resident>> {
    return this.http.put<ApiResponse<Resident>>(`${this.API_URL}/${id}`, resident);
  }
  
  /**
   * Approve or reject resident
   */
  approveResident(id: string, approve: boolean, notes?: string): Observable<ApiResponse<Resident>> {
    return this.http.post<ApiResponse<Resident>>(`${this.API_URL}/${id}/approve`, {
      residentId: id,
      approve,
      notes
    });
  }
  
  /**
   * Delete resident
   */
  deleteResident(id: string): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.API_URL}/${id}`);
  }
}
