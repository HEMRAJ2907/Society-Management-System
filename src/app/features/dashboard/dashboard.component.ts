import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { AuthService } from '@app/core/services/auth.service';

interface StatCard {
  title: string;
  value: string | number;
  icon: string;
  color: string;
  trend?: string;
  trendUp?: boolean;
}

interface RecentActivity {
  id: string;
  type: 'entry' | 'exit' | 'approval' | 'registration';
  description: string;
  time: string;
  icon: string;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatTableModule,
    MatChipsModule
  ],
  template: `
    <div class="dashboard">
      <!-- Welcome Banner -->
      <div class="welcome-banner animate-fadeIn">
        <div class="welcome-content">
          <h1>Welcome back, {{ userName() }}! 👋</h1>
          <p>Here's what's happening in your society today.</p>
        </div>
        <div class="welcome-actions">
          @if (isAdmin()) {
            <button mat-raised-button color="primary" routerLink="/admin/residents">
              <mat-icon>people</mat-icon>
              Manage Residents
            </button>
          }
          <button mat-raised-button routerLink="/entry-exit/check">
            <mat-icon>qr_code_scanner</mat-icon>
            Quick Check-In
          </button>
        </div>
      </div>
      
      <!-- Stats Grid -->
      <div class="stats-grid">
        @for (stat of stats(); track stat.title) {
          <div class="stat-card animate-fadeIn" [style.--accent-color]="stat.color">
            <div class="stat-icon">
              <mat-icon>{{ stat.icon }}</mat-icon>
            </div>
            <div class="stat-content">
              <span class="stat-value">{{ stat.value }}</span>
              <span class="stat-title">{{ stat.title }}</span>
              @if (stat.trend) {
                <span class="stat-trend" [class.up]="stat.trendUp" [class.down]="!stat.trendUp">
                  <mat-icon>{{ stat.trendUp ? 'trending_up' : 'trending_down' }}</mat-icon>
                  {{ stat.trend }}
                </span>
              }
            </div>
          </div>
        }
      </div>
      
      <!-- Main Content Grid -->
      <div class="content-grid">
        <!-- Recent Activity -->
        <mat-card class="activity-card">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>history</mat-icon>
              Recent Activity
            </mat-card-title>
            <button mat-button color="primary" routerLink="/entry-exit/logs">View All</button>
          </mat-card-header>
          <mat-card-content>
            <div class="activity-list">
              @for (activity of recentActivities(); track activity.id) {
                <div class="activity-item animate-slideIn">
                  <div class="activity-icon" [class]="activity.type">
                    <mat-icon>{{ activity.icon }}</mat-icon>
                  </div>
                  <div class="activity-info">
                    <span class="activity-desc">{{ activity.description }}</span>
                    <span class="activity-time">{{ activity.time }}</span>
                  </div>
                </div>
              }
              
              @if (recentActivities().length === 0) {
                <div class="empty-state">
                  <mat-icon>inbox</mat-icon>
                  <p>No recent activity</p>
                </div>
              }
            </div>
          </mat-card-content>
        </mat-card>
        
        <!-- Quick Actions -->
        <mat-card class="quick-actions-card">
          <mat-card-header>
            <mat-card-title>
              <mat-icon>flash_on</mat-icon>
              Quick Actions
            </mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="quick-actions">
              <a class="action-item" routerLink="/entry-exit/check">
                <div class="action-icon entry">
                  <mat-icon>login</mat-icon>
                </div>
                <span>Check In</span>
              </a>
              <a class="action-item" routerLink="/entry-exit/check">
                <div class="action-icon exit">
                  <mat-icon>logout</mat-icon>
                </div>
                <span>Check Out</span>
              </a>
              <a class="action-item" routerLink="/resident/profile">
                <div class="action-icon profile">
                  <mat-icon>person</mat-icon>
                </div>
                <span>My Profile</span>
              </a>
              <a class="action-item" routerLink="/entry-exit/logs">
                <div class="action-icon logs">
                  <mat-icon>history</mat-icon>
                </div>
                <span>View Logs</span>
              </a>
              @if (isAdmin()) {
                <a class="action-item" routerLink="/admin/approvals">
                  <div class="action-icon approvals">
                    <mat-icon>pending_actions</mat-icon>
                  </div>
                  <span>Approvals</span>
                </a>
                <a class="action-item" routerLink="/admin/societies">
                  <div class="action-icon societies">
                    <mat-icon>business</mat-icon>
                  </div>
                  <span>Societies</span>
                </a>
              }
            </div>
          </mat-card-content>
        </mat-card>
        
        <!-- Current Status (for residents) -->
        @if (!isAdmin()) {
          <mat-card class="status-card">
            <mat-card-header>
              <mat-card-title>
                <mat-icon>home</mat-icon>
                Your Status
              </mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div class="status-info">
                <div class="status-item">
                  <span class="label">Current Status</span>
                  <mat-chip [class.inside]="isInside()" [class.outside]="!isInside()">
                    <mat-icon>{{ isInside() ? 'home' : 'directions_walk' }}</mat-icon>
                    {{ isInside() ? 'Inside Society' : 'Outside' }}
                  </mat-chip>
                </div>
                <div class="status-item">
                  <span class="label">Unit Number</span>
                  <span class="value">A-101</span>
                </div>
                <div class="status-item">
                  <span class="label">Last Entry</span>
                  <span class="value">Today, 9:30 AM</span>
                </div>
                <div class="status-item">
                  <span class="label">This Month</span>
                  <span class="value">23 Entries • 22 Exits</span>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        }
        
        <!-- Pending Approvals (for admins) -->
        @if (isAdmin()) {
          <mat-card class="approvals-card">
            <mat-card-header>
              <mat-card-title>
                <mat-icon>pending_actions</mat-icon>
                Pending Approvals
              </mat-card-title>
              <mat-chip color="warn">3 pending</mat-chip>
            </mat-card-header>
            <mat-card-content>
              <div class="pending-list">
                <div class="pending-item">
                  <div class="pending-avatar">JD</div>
                  <div class="pending-info">
                    <span class="name">John Doe</span>
                    <span class="unit">Unit B-202 • Owner</span>
                  </div>
                  <div class="pending-actions">
                    <button mat-icon-button color="primary">
                      <mat-icon>check_circle</mat-icon>
                    </button>
                    <button mat-icon-button color="warn">
                      <mat-icon>cancel</mat-icon>
                    </button>
                  </div>
                </div>
                <div class="pending-item">
                  <div class="pending-avatar">AS</div>
                  <div class="pending-info">
                    <span class="name">Alice Smith</span>
                    <span class="unit">Unit C-105 • Tenant</span>
                  </div>
                  <div class="pending-actions">
                    <button mat-icon-button color="primary">
                      <mat-icon>check_circle</mat-icon>
                    </button>
                    <button mat-icon-button color="warn">
                      <mat-icon>cancel</mat-icon>
                    </button>
                  </div>
                </div>
              </div>
              <button mat-button color="primary" routerLink="/admin/approvals" class="view-all-btn">
                View All Approvals
              </button>
            </mat-card-content>
          </mat-card>
        }
      </div>
    </div>
  `,
  styles: [`
    .dashboard {
      max-width: 1400px;
      margin: 0 auto;
    }
    
    .welcome-banner {
      background: var(--primary-gradient);
      border-radius: var(--border-radius-xl);
      padding: 2rem;
      margin-bottom: 1.5rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      color: white;
      
      h1 {
        font-size: 1.75rem;
        margin: 0 0 0.5rem;
      }
      
      p {
        margin: 0;
        opacity: 0.9;
      }
      
      .welcome-actions {
        display: flex;
        gap: 1rem;
        
        button {
          background: rgba(255, 255, 255, 0.2);
          color: white;
          backdrop-filter: blur(10px);
          
          &:hover {
            background: rgba(255, 255, 255, 0.3);
          }
        }
      }
      
      @media (max-width: 768px) {
        flex-direction: column;
        text-align: center;
        gap: 1rem;
        
        .welcome-actions {
          flex-direction: column;
          width: 100%;
          
          button {
            width: 100%;
          }
        }
      }
    }
    
    .stats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 1rem;
      margin-bottom: 1.5rem;
    }
    
    .stat-card {
      background: var(--bg-card);
      border-radius: var(--border-radius-lg);
      padding: 1.5rem;
      display: flex;
      align-items: center;
      gap: 1rem;
      box-shadow: var(--shadow-md);
      transition: all var(--transition-normal);
      
      &:hover {
        transform: translateY(-4px);
        box-shadow: var(--shadow-lg);
      }
      
      .stat-icon {
        width: 60px;
        height: 60px;
        border-radius: 16px;
        background: var(--accent-color, var(--primary-gradient));
        display: flex;
        align-items: center;
        justify-content: center;
        
        mat-icon {
          color: white;
          font-size: 28px;
          width: 28px;
          height: 28px;
        }
      }
      
      .stat-content {
        display: flex;
        flex-direction: column;
        
        .stat-value {
          font-size: 1.75rem;
          font-weight: 700;
          color: var(--text-primary);
        }
        
        .stat-title {
          font-size: 0.875rem;
          color: var(--text-secondary);
        }
        
        .stat-trend {
          display: flex;
          align-items: center;
          gap: 0.25rem;
          font-size: 0.75rem;
          margin-top: 0.25rem;
          
          mat-icon {
            font-size: 16px;
            width: 16px;
            height: 16px;
          }
          
          &.up {
            color: var(--success-color);
          }
          
          &.down {
            color: var(--danger-color);
          }
        }
      }
    }
    
    .content-grid {
      display: grid;
      grid-template-columns: 2fr 1fr;
      gap: 1.5rem;
      
      @media (max-width: 1024px) {
        grid-template-columns: 1fr;
      }
    }
    
    mat-card {
      border-radius: var(--border-radius-lg);
      box-shadow: var(--shadow-md);
      
      mat-card-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        padding-bottom: 1rem;
        margin-bottom: 1rem;
        border-bottom: 1px solid var(--border-color);
        
        mat-card-title {
          display: flex;
          align-items: center;
          gap: 0.5rem;
          font-size: 1.1rem;
          margin: 0;
          
          mat-icon {
            color: var(--primary-color);
          }
        }
      }
    }
    
    .activity-list {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }
    
    .activity-item {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 0.75rem;
      border-radius: var(--border-radius);
      background: var(--bg-secondary);
      transition: all var(--transition-fast);
      
      &:hover {
        background: var(--border-color);
      }
      
      .activity-icon {
        width: 40px;
        height: 40px;
        border-radius: 10px;
        display: flex;
        align-items: center;
        justify-content: center;
        
        &.entry {
          background: rgba(72, 187, 120, 0.2);
          mat-icon { color: var(--success-color); }
        }
        
        &.exit {
          background: rgba(237, 137, 54, 0.2);
          mat-icon { color: var(--warning-color); }
        }
        
        &.approval {
          background: rgba(102, 126, 234, 0.2);
          mat-icon { color: var(--primary-color); }
        }
        
        &.registration {
          background: rgba(66, 153, 225, 0.2);
          mat-icon { color: var(--info-color); }
        }
      }
      
      .activity-info {
        flex: 1;
        display: flex;
        flex-direction: column;
        
        .activity-desc {
          font-weight: 500;
          color: var(--text-primary);
        }
        
        .activity-time {
          font-size: 0.75rem;
          color: var(--text-muted);
        }
      }
    }
    
    .empty-state {
      text-align: center;
      padding: 2rem;
      color: var(--text-muted);
      
      mat-icon {
        font-size: 48px;
        width: 48px;
        height: 48px;
        margin-bottom: 1rem;
      }
    }
    
    .quick-actions {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 1rem;
    }
    
    .action-item {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 0.75rem;
      padding: 1.25rem;
      border-radius: var(--border-radius);
      background: var(--bg-secondary);
      text-decoration: none;
      transition: all var(--transition-normal);
      
      &:hover {
        transform: translateY(-2px);
        box-shadow: var(--shadow-md);
        
        .action-icon {
          transform: scale(1.1);
        }
      }
      
      .action-icon {
        width: 48px;
        height: 48px;
        border-radius: 12px;
        display: flex;
        align-items: center;
        justify-content: center;
        transition: transform var(--transition-fast);
        
        mat-icon {
          color: white;
        }
        
        &.entry { background: linear-gradient(135deg, #48bb78, #38a169); }
        &.exit { background: linear-gradient(135deg, #ed8936, #dd6b20); }
        &.profile { background: linear-gradient(135deg, #667eea, #764ba2); }
        &.logs { background: linear-gradient(135deg, #4299e1, #3182ce); }
        &.approvals { background: linear-gradient(135deg, #f56565, #e53e3e); }
        &.societies { background: linear-gradient(135deg, #9f7aea, #805ad5); }
      }
      
      span {
        font-weight: 500;
        color: var(--text-primary);
        font-size: 0.875rem;
      }
    }
    
    .status-info {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }
    
    .status-item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      
      .label {
        color: var(--text-secondary);
        font-size: 0.875rem;
      }
      
      .value {
        font-weight: 500;
        color: var(--text-primary);
      }
      
      mat-chip {
        &.inside {
          background: rgba(72, 187, 120, 0.2);
          color: var(--success-color);
        }
        
        &.outside {
          background: rgba(160, 174, 192, 0.2);
          color: var(--text-secondary);
        }
      }
    }
    
    .pending-list {
      display: flex;
      flex-direction: column;
      gap: 1rem;
    }
    
    .pending-item {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 0.75rem;
      border-radius: var(--border-radius);
      background: var(--bg-secondary);
      
      .pending-avatar {
        width: 40px;
        height: 40px;
        border-radius: 10px;
        background: var(--primary-gradient);
        color: white;
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 600;
        font-size: 0.875rem;
      }
      
      .pending-info {
        flex: 1;
        display: flex;
        flex-direction: column;
        
        .name {
          font-weight: 500;
          color: var(--text-primary);
        }
        
        .unit {
          font-size: 0.75rem;
          color: var(--text-muted);
        }
      }
    }
    
    .view-all-btn {
      width: 100%;
      margin-top: 1rem;
    }
  `]
})
export class DashboardComponent implements OnInit {
  private authService = inject(AuthService);
  
  stats = signal<StatCard[]>([]);
  recentActivities = signal<RecentActivity[]>([]);
  isInside = signal(true);
  
  ngOnInit(): void {
    this.loadDashboardData();
  }
  
  userName(): string {
    return this.authService.currentUser()?.firstName || 'User';
  }
  
  isAdmin(): boolean {
    return this.authService.hasAnyRole(['Admin', 'SuperAdmin']);
  }
  
  private loadDashboardData(): void {
    // Set mock stats based on role
    if (this.isAdmin()) {
      this.stats.set([
        { title: 'Total Residents', value: 156, icon: 'people', color: 'linear-gradient(135deg, #667eea, #764ba2)', trend: '+12%', trendUp: true },
        { title: 'Today Entries', value: 45, icon: 'login', color: 'linear-gradient(135deg, #48bb78, #38a169)', trend: '+8%', trendUp: true },
        { title: 'Today Exits', value: 38, icon: 'logout', color: 'linear-gradient(135deg, #ed8936, #dd6b20)' },
        { title: 'Pending Approvals', value: 3, icon: 'pending_actions', color: 'linear-gradient(135deg, #f56565, #e53e3e)' }
      ]);
    } else {
      this.stats.set([
        { title: 'This Month Entries', value: 23, icon: 'login', color: 'linear-gradient(135deg, #48bb78, #38a169)' },
        { title: 'This Month Exits', value: 22, icon: 'logout', color: 'linear-gradient(135deg, #ed8936, #dd6b20)' },
        { title: 'Family Members', value: 4, icon: 'family_restroom', color: 'linear-gradient(135deg, #667eea, #764ba2)' },
        { title: 'Vehicles', value: 2, icon: 'directions_car', color: 'linear-gradient(135deg, #4299e1, #3182ce)' }
      ]);
    }
    
    // Set mock recent activities
    this.recentActivities.set([
      { id: '1', type: 'entry', description: 'Rahul Sharma checked in via Gate 1', time: '5 mins ago', icon: 'login' },
      { id: '2', type: 'exit', description: 'Priya Patel checked out via Main Gate', time: '15 mins ago', icon: 'logout' },
      { id: '3', type: 'approval', description: 'New resident John Doe approved', time: '1 hour ago', icon: 'check_circle' },
      { id: '4', type: 'entry', description: 'Amit Kumar checked in via Gate 2', time: '2 hours ago', icon: 'login' },
      { id: '5', type: 'registration', description: 'New registration request from Alice', time: '3 hours ago', icon: 'person_add' }
    ]);
  }
}
