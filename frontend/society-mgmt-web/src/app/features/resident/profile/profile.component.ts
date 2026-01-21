import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatTabsModule } from '@angular/material/tabs';
import { AuthService } from '@app/core/services/auth.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatIconModule, MatButtonModule, MatChipsModule, MatTabsModule],
  template: `
    <div class="profile-container">
      <!-- Profile Header -->
      <div class="profile-header animate-fadeIn">
        <div class="profile-cover"></div>
        <div class="profile-info">
          <div class="avatar-container">
            <div class="avatar">{{ initials }}</div>
            <button mat-mini-fab color="primary" class="edit-btn">
              <mat-icon>camera_alt</mat-icon>
            </button>
          </div>
          <div class="user-info">
            <h1>{{ userName }}</h1>
            <p>{{ userEmail }}</p>
            <div class="badges">
              @for (role of userRoles; track role) {
                <mat-chip>{{ role }}</mat-chip>
              }
              <mat-chip class="status-chip">
                <mat-icon>check_circle</mat-icon>
                Verified
              </mat-chip>
            </div>
          </div>
          <button mat-raised-button color="primary" class="edit-profile-btn">
            <mat-icon>edit</mat-icon>
            Edit Profile
          </button>
        </div>
      </div>
      
      <!-- Profile Content -->
      <div class="profile-content">
        <mat-tab-group animationDuration="300ms">
          <mat-tab label="Personal Info">
            <div class="tab-content">
              <mat-card class="info-card">
                <mat-card-header>
                  <mat-card-title>Personal Information</mat-card-title>
                </mat-card-header>
                <mat-card-content>
                  <div class="info-grid">
                    <div class="info-item">
                      <mat-icon>person</mat-icon>
                      <div>
                        <label>Full Name</label>
                        <span>{{ userName }}</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>email</mat-icon>
                      <div>
                        <label>Email</label>
                        <span>{{ userEmail }}</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>phone</mat-icon>
                      <div>
                        <label>Phone</label>
                        <span>+91 98765 43210</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>calendar_today</mat-icon>
                      <div>
                        <label>Member Since</label>
                        <span>January 2024</span>
                      </div>
                    </div>
                  </div>
                </mat-card-content>
              </mat-card>
              
              <mat-card class="info-card">
                <mat-card-header>
                  <mat-card-title>Residence Details</mat-card-title>
                </mat-card-header>
                <mat-card-content>
                  <div class="info-grid">
                    <div class="info-item">
                      <mat-icon>business</mat-icon>
                      <div>
                        <label>Society</label>
                        <span>Green Valley Society</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>apartment</mat-icon>
                      <div>
                        <label>Building</label>
                        <span>Tower A</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>home</mat-icon>
                      <div>
                        <label>Unit</label>
                        <span>A-101</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>category</mat-icon>
                      <div>
                        <label>Resident Type</label>
                        <span>Owner</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>family_restroom</mat-icon>
                      <div>
                        <label>Family Members</label>
                        <span>4</span>
                      </div>
                    </div>
                    <div class="info-item">
                      <mat-icon>directions_car</mat-icon>
                      <div>
                        <label>Vehicles</label>
                        <span>2</span>
                      </div>
                    </div>
                  </div>
                </mat-card-content>
              </mat-card>
            </div>
          </mat-tab>
          
          <mat-tab label="Activity">
            <div class="tab-content">
              <mat-card class="info-card">
                <mat-card-header>
                  <mat-card-title>Recent Activity</mat-card-title>
                </mat-card-header>
                <mat-card-content>
                  <div class="activity-timeline">
                    <div class="timeline-item entry">
                      <div class="timeline-icon"><mat-icon>login</mat-icon></div>
                      <div class="timeline-content">
                        <strong>Checked in</strong>
                        <span>via Main Gate</span>
                        <time>Today, 9:30 AM</time>
                      </div>
                    </div>
                    <div class="timeline-item exit">
                      <div class="timeline-icon"><mat-icon>logout</mat-icon></div>
                      <div class="timeline-content">
                        <strong>Checked out</strong>
                        <span>via Gate 2</span>
                        <time>Yesterday, 6:45 PM</time>
                      </div>
                    </div>
                    <div class="timeline-item entry">
                      <div class="timeline-icon"><mat-icon>login</mat-icon></div>
                      <div class="timeline-content">
                        <strong>Checked in</strong>
                        <span>via Main Gate</span>
                        <time>Yesterday, 8:00 AM</time>
                      </div>
                    </div>
                  </div>
                </mat-card-content>
              </mat-card>
            </div>
          </mat-tab>
        </mat-tab-group>
      </div>
    </div>
  `,
  styles: [`
    .profile-container { max-width: 1000px; margin: 0 auto; }
    .profile-header {
      background: var(--bg-card); border-radius: var(--border-radius-xl); overflow: hidden; margin-bottom: 1.5rem;
      .profile-cover { height: 150px; background: var(--primary-gradient); }
      .profile-info {
        display: flex; align-items: flex-end; gap: 1.5rem; padding: 0 2rem 2rem; margin-top: -50px; flex-wrap: wrap;
        .avatar-container { position: relative;
          .avatar { width: 120px; height: 120px; border-radius: 24px; background: var(--primary-gradient); color: white; font-size: 2.5rem; font-weight: 700; display: flex; align-items: center; justify-content: center; border: 4px solid var(--bg-card); }
          .edit-btn { position: absolute; bottom: 0; right: 0; }
        }
        .user-info { flex: 1; padding-top: 50px;
          h1 { margin: 0; font-size: 1.75rem; }
          p { margin: 0.25rem 0 0.75rem; color: var(--text-secondary); }
          .badges { display: flex; gap: 0.5rem; flex-wrap: wrap;
            .status-chip { background: rgba(72, 187, 120, 0.2) !important; color: var(--success-color) !important; }
          }
        }
        .edit-profile-btn { margin-left: auto; background: var(--primary-gradient); }
      }
    }
    .tab-content { padding: 1.5rem 0; }
    .info-card { border-radius: var(--border-radius-lg); margin-bottom: 1.5rem;
      mat-card-title { font-size: 1.1rem; color: var(--text-primary); }
    }
    .info-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: 1.5rem; }
    .info-item { display: flex; gap: 1rem; align-items: flex-start;
      mat-icon { color: var(--primary-color); background: rgba(102, 126, 234, 0.1); padding: 0.75rem; border-radius: 12px; }
      label { display: block; font-size: 0.75rem; color: var(--text-muted); text-transform: uppercase; letter-spacing: 0.5px; }
      span { font-weight: 500; color: var(--text-primary); }
    }
    .activity-timeline { position: relative; padding-left: 2rem;
      &::before { content: ''; position: absolute; left: 19px; top: 0; bottom: 0; width: 2px; background: var(--border-color); }
    }
    .timeline-item { position: relative; margin-bottom: 1.5rem; display: flex; gap: 1rem;
      .timeline-icon { width: 40px; height: 40px; border-radius: 50%; display: flex; align-items: center; justify-content: center; position: relative; z-index: 1;
        mat-icon { color: white; }
      }
      &.entry .timeline-icon { background: var(--success-color); }
      &.exit .timeline-icon { background: var(--warning-color); }
      .timeline-content { flex: 1;
        strong { display: block; color: var(--text-primary); }
        span { color: var(--text-secondary); font-size: 0.875rem; }
        time { display: block; font-size: 0.75rem; color: var(--text-muted); margin-top: 0.25rem; }
      }
    }
    @media (max-width: 768px) {
      .profile-info { flex-direction: column; align-items: center; text-align: center;
        .user-info { padding-top: 1rem; }
        .badges { justify-content: center; }
        .edit-profile-btn { width: 100%; margin: 1rem 0 0; }
      }
    }
  `]
})
export class ProfileComponent {
  private authService = inject(AuthService);
  
  get userName(): string {
    const user = this.authService.currentUser();
    return user ? `${user.firstName} ${user.lastName}` : 'John Doe';
  }
  
  get userEmail(): string {
    return this.authService.currentUser()?.email || 'john@email.com';
  }
  
  get userRoles(): string[] {
    return this.authService.currentUser()?.roles || ['Resident'];
  }
  
  get initials(): string {
    const user = this.authService.currentUser();
    if (user) {
      return `${user.firstName[0]}${user.lastName[0]}`;
    }
    return 'JD';
  }
}
