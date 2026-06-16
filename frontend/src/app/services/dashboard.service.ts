import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { DashboardData } from '../models/dashboard.models';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly apiUrl = 'http://localhost:5244/api/dashboard';
  constructor(private readonly http: HttpClient) {}
  getDashboard(): Observable<DashboardData> { return this.http.get<DashboardData>(this.apiUrl); }
}
