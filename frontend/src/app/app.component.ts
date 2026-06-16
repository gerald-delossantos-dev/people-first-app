import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { DashboardService } from './services/dashboard.service';
import { DashboardData } from './models/dashboard.models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  dashboard?: DashboardData;
  loading = true;
  navItems = ['Dashboard','Measure what matters','Employee feedback','Employee badges','Goals & OKRs','Performance','Learning & Growth','Employees','Attendance','Leave Management','Payroll','Reports & Analytics','Company','Settings'];

  constructor(private readonly dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.dashboardService.getDashboard().subscribe({
      next: data => { this.dashboard = data; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }
}
