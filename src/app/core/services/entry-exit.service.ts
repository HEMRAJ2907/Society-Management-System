import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import { ApiResponse, PagedResult } from '../models/auth.model';
import { 
  EntryExitLog, 
  EntryExitFilter, 
  EntryExitSummary, 
  CheckInRequest, 
  CheckOutRequest 
} from '../models/entry-exit.model';

@Injectable({
  providedIn: 'root'
})
export class EntryExitService {
  private http = inject(HttpClient);
  private readonly API_URL = `${environment.apiUrl}/entry-exit`;
  
  /**
   * Get entry/exit logs with filtering
   */
  getLogs(filter: EntryExitFilter): Observable<ApiResponse<PagedResult<EntryExitLog>>> {
    let params = new HttpParams()
      .set('pageNumber', filter.pageNumber.toString())
      .set('pageSize', filter.pageSize.toString());
    
    if (filter.societyId) {
      params = params.set('societyId', filter.societyId);
    }
    if (filter.residentId) {
      params = params.set('residentId', filter.residentId);
    }
    if (filter.logType !== undefined) {
      params = params.set('logType', filter.logType.toString());
    }
    if (filter.fromDate) {
      params = params.set('fromDate', filter.fromDate.toISOString());
    }
    if (filter.toDate) {
      params = params.set('toDate', filter.toDate.toISOString());
    }
    if (filter.gateName) {
      params = params.set('gateName', filter.gateName);
    }
    
    return this.http.get<ApiResponse<PagedResult<EntryExitLog>>>(this.API_URL, { params });
  }
  
  /**
   * Get log by ID
   */
  getLogById(id: string): Observable<ApiResponse<EntryExitLog>> {
    return this.http.get<ApiResponse<EntryExitLog>>(`${this.API_URL}/${id}`);
  }
  
  /**
   * Get logs for a resident
   */
  getLogsByResident(residentId: string, limit: number = 10): Observable<ApiResponse<EntryExitLog[]>> {
    return this.http.get<ApiResponse<EntryExitLog[]>>(`${this.API_URL}/resident/${residentId}`, {
      params: { limit: limit.toString() }
    });
  }
  
  /**
   * Get summary statistics
   */
  getSummary(societyId: string): Observable<ApiResponse<EntryExitSummary>> {
    return this.http.get<ApiResponse<EntryExitSummary>>(`${this.API_URL}/summary/${societyId}`);
  }
  
  /**
   * Check if resident is inside
   */
  getResidentStatus(residentId: string): Observable<ApiResponse<boolean>> {
    return this.http.get<ApiResponse<boolean>>(`${this.API_URL}/status/${residentId}`);
  }
  
  /**
   * Record check-in
   */
  checkIn(request: CheckInRequest): Observable<ApiResponse<EntryExitLog>> {
    return this.http.post<ApiResponse<EntryExitLog>>(`${this.API_URL}/check-in`, request);
  }
  
  /**
   * Record check-out
   */
  checkOut(request: CheckOutRequest): Observable<ApiResponse<EntryExitLog>> {
    return this.http.post<ApiResponse<EntryExitLog>>(`${this.API_URL}/check-out`, request);
  }
}
