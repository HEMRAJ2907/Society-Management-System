import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatExpansionModule } from '@angular/material/expansion';
import { AuthService } from '../../services/auth.service';

interface NavItem {
  label: string;
  route: string;
  icon: string;
  roles?: string[];
  children?: NavItem[];
}

@Component({
  selector: 'app-sidenav',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    MatListModule,
    MatIconModule,
    MatExpansionModule
  ],
  template: `
    <div class="sidenav-content">
      <!-- Logo Section -->
      <div class="sidenav-header">
        <div class="logo">
          <div class="logo-icon">
            <mat-icon>apartment</mat-icon>
          </div>
          <div class="logo-text">
            <span class="brand">SocietyMgmt</span>
            <span class="tagline">Residential Portal</span>
          </div>
        </div>
      </div>
      
      <!-- Navigation Items -->
      <mat-nav-list class="nav-list">
        @for (item of filteredNavItems; track item.route) {
          @if (item.children && item.children.length > 0) {
            <mat-expansion-panel class="nav-expansion">
              <mat-expansion-panel-header>
                <mat-panel-title>
                  <mat-icon>{{ item.icon }}</mat-icon>
                  <span>{{ item.label }}</span>
                </mat-panel-title>
              </mat-expansion-panel-header>
              
              @for (child of item.children; track child.route) {
                @if (canShow(child)) {
                  <a mat-list-item 
                     [routerLink]="child.route" 
                     routerLinkActive="active"
                     class="nav-child-item">
                    <mat-icon matListItemIcon>{{ child.icon }}</mat-icon>
                    <span>{{ child.label }}</span>
                  </a>
                }
              }
            </mat-expansion-panel>
          } @else {
            <a mat-list-item 
               [routerLink]="item.route" 
               routerLinkActive="active"
               class="nav-item">
              <mat-icon matListItemIcon>{{ item.icon }}</mat-icon>
              <span>{{ item.label }}</span>
            </a>
          }
        }
      </mat-nav-list>
      
      <!-- Footer Section -->
      <div class="sidenav-footer">
        <div class="version-info">
          <mat-icon>info</mat-icon>
          <span>Version 1.0.0</span>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .sidenav-content {
      display: flex;
      flex-direction: column;
      height: 100%;
    }
    
    .sidenav-header {
      padding: 1.5rem;
      border-bottom: 1px solid var(--border-color);
    }
    
    .logo {
      display: flex;
      align-items: center;
      gap: 0.75rem;
    }
    
    .logo-icon {
      width: 48px;
      height: 48px;
      border-radius: 12px;
      background: var(--primary-gradient);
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
    
    .logo-text {
      display: flex;
      flex-direction: column;
      
      .brand {
        font-size: 1.25rem;
        font-weight: 700;
        color: var(--text-primary);
      }
      
      .tagline {
        font-size: 0.75rem;
        color: var(--text-secondary);
      }
    }
    
    .nav-list {
      flex: 1;
      padding: 1rem 0.5rem;
      overflow-y: auto;
    }
    
    .nav-item, .nav-child-item {
      margin: 0.25rem 0;
      border-radius: var(--border-radius);
      transition: all var(--transition-fast);
      
      mat-icon {
        color: var(--text-secondary);
        margin-right: 1rem;
      }
      
      span {
        font-weight: 500;
        color: var(--text-primary);
      }
      
      &:hover {
        background: var(--bg-secondary);
        
        mat-icon {
          color: var(--primary-color);
        }
      }
      
      &.active {
        background: var(--primary-gradient);
        
        mat-icon, span {
          color: white;
        }
      }
    }
    
    .nav-child-item {
      padding-left: 2.5rem !important;
    }
    
    .nav-expansion {
      background: transparent;
      box-shadow: none;
      
      ::ng-deep .mat-expansion-panel-header {
        padding: 0 1rem;
        border-radius: var(--border-radius);
        
        &:hover {
          background: var(--bg-secondary);
        }
      }
      
      ::ng-deep .mat-expansion-panel-header-title {
        display: flex;
        align-items: center;
        gap: 1rem;
        font-weight: 500;
        
        mat-icon {
          color: var(--text-secondary);
        }
      }
      
      ::ng-deep .mat-expansion-panel-body {
        padding: 0;
      }
    }
    
    .sidenav-footer {
      padding: 1rem;
      border-top: 1px solid var(--border-color);
    }
    
    .version-info {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.75rem;
      color: var(--text-muted);
      
      mat-icon {
        font-size: 16px;
        width: 16px;
        height: 16px;
      }
    }
  `]
})
export class SidenavComponent {
  private authService = inject(AuthService);
  
  navItems: NavItem[] = [
    { label: 'Dashboard', route: '/dashboard', icon: 'dashboard' },
    { 
      label: 'Admin', 
      route: '/admin', 
      icon: 'admin_panel_settings',
      roles: ['Admin', 'SuperAdmin'],
      children: [
        { label: 'Societies', route: '/admin/societies', icon: 'business', roles: ['Admin', 'SuperAdmin'] },
        { label: 'Residents', route: '/admin/residents', icon: 'people', roles: ['Admin', 'SuperAdmin'] },
        { label: 'Approvals', route: '/admin/approvals', icon: 'pending_actions', roles: ['Admin', 'SuperAdmin'] },
        { label: 'Users', route: '/admin/users', icon: 'manage_accounts', roles: ['SuperAdmin'] }
      ]
    },
    { 
      label: 'Entry/Exit', 
      route: '/entry-exit', 
      icon: 'door_sliding',
      children: [
        { label: 'Check In/Out', route: '/entry-exit/check', icon: 'qr_code_scanner' },
        { label: 'Logs', route: '/entry-exit/logs', icon: 'history' },
        { label: 'Reports', route: '/entry-exit/reports', icon: 'assessment', roles: ['Admin', 'SuperAdmin'] }
      ]
    },
    { 
      label: 'My Profile', 
      route: '/resident', 
      icon: 'person',
      children: [
        { label: 'Profile', route: '/resident/profile', icon: 'account_circle' },
        { label: 'My Entries', route: '/resident/entries', icon: 'list' },
        { label: 'Settings', route: '/resident/settings', icon: 'settings' }
      ]
    }
  ];
  
  get filteredNavItems(): NavItem[] {
    return this.navItems.filter(item => this.canShow(item));
  }
  
  canShow(item: NavItem): boolean {
    if (!item.roles || item.roles.length === 0) {
      return true;
    }
    return this.authService.hasAnyRole(item.roles);
  }
}
