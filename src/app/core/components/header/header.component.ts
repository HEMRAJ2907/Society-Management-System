import { Component, Output, EventEmitter, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { MatBadgeModule } from '@angular/material/badge';
import { MatTooltipModule } from '@angular/material/tooltip';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    MatBadgeModule,
    MatTooltipModule
  ],
  template: `
    <mat-toolbar class="header">
      <div class="header-left">
        <button mat-icon-button (click)="toggleSidenav.emit()" matTooltip="Toggle Menu">
          <mat-icon>menu</mat-icon>
        </button>
        
        <h1 class="app-title">Society Management</h1>
      </div>
      
      <div class="header-right">
        <!-- Notifications -->
        <button mat-icon-button matTooltip="Notifications" [matBadge]="'3'" matBadgeColor="warn" matBadgeSize="small">
          <mat-icon>notifications</mat-icon>
        </button>
        
        <!-- Theme Toggle -->
        <button mat-icon-button (click)="toggleTheme.emit()" matTooltip="Toggle Theme">
          <mat-icon>dark_mode</mat-icon>
        </button>
        
        <!-- User Menu -->
        <button mat-button [matMenuTriggerFor]="userMenu" class="user-menu-trigger">
          <div class="user-avatar">
            <mat-icon>account_circle</mat-icon>
          </div>
          <span class="user-name">{{ userName }}</span>
          <mat-icon>arrow_drop_down</mat-icon>
        </button>
        
        <mat-menu #userMenu="matMenu" xPosition="before">
          <div class="user-menu-header">
            <strong>{{ userName }}</strong>
            <small>{{ userEmail }}</small>
            <span class="user-role">{{ userRole }}</span>
          </div>
          <hr style="border: none; border-top: 1px solid var(--border-color); margin: 0;">
          <button mat-menu-item routerLink="/resident/profile">
            <mat-icon>person</mat-icon>
            <span>My Profile</span>
          </button>
          <button mat-menu-item routerLink="/resident/settings">
            <mat-icon>settings</mat-icon>
            <span>Settings</span>
          </button>
          <hr style="border: none; border-top: 1px solid var(--border-color); margin: 0;">
          <button mat-menu-item (click)="logout()" class="logout-btn">
            <mat-icon>logout</mat-icon>
            <span>Logout</span>
          </button>
        </mat-menu>
      </div>
    </mat-toolbar>
  `,
  styles: [`
    .header {
      position: sticky;
      top: 0;
      z-index: 100;
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 0 1rem;
      background: var(--bg-card);
      border-bottom: 1px solid var(--border-color);
      height: 64px;
    }
    
    .header-left {
      display: flex;
      align-items: center;
      gap: 0.5rem;
    }
    
    .app-title {
      font-size: 1.25rem;
      font-weight: 600;
      margin: 0;
      background: var(--primary-gradient);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
      background-clip: text;
      
      @media (max-width: 600px) {
        display: none;
      }
    }
    
    .header-right {
      display: flex;
      align-items: center;
      gap: 0.5rem;
    }
    
    .user-menu-trigger {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.5rem;
      border-radius: var(--border-radius);
      
      &:hover {
        background: var(--bg-secondary);
      }
    }
    
    .user-avatar {
      width: 36px;
      height: 36px;
      border-radius: 50%;
      overflow: hidden;
      display: flex;
      align-items: center;
      justify-content: center;
      background: var(--primary-gradient);
      
      img {
        width: 100%;
        height: 100%;
        object-fit: cover;
      }
      
      mat-icon {
        color: white;
        font-size: 28px;
        width: 28px;
        height: 28px;
      }
    }
    
    .user-name {
      font-weight: 500;
      
      @media (max-width: 600px) {
        display: none;
      }
    }
    
    .user-menu-header {
      padding: 1rem;
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
      
      small {
        color: var(--text-secondary);
      }
      
      .user-role {
        font-size: 0.75rem;
        color: var(--primary-color);
        font-weight: 500;
        text-transform: uppercase;
      }
    }
    
    .logout-btn {
      color: var(--danger-color);
    }
  `]
})
export class HeaderComponent {
  @Output() toggleSidenav = new EventEmitter<void>();
  @Output() toggleTheme = new EventEmitter<void>();
  
  private authService = inject(AuthService);
  
  get user() {
    return this.authService.currentUser();
  }
  
  get userName(): string {
    const u = this.user;
    return u ? `${u.firstName} ${u.lastName}` : 'User';
  }
  
  get userEmail(): string {
    return this.user?.email || '';
  }
  
  get userRole(): string {
    return this.user?.roles?.[0] || 'User';
  }
  
  logout(): void {
    this.authService.logout();
  }
}
