import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { MatListModule } from '@angular/material/list';
import { HeaderComponent } from './core/components/header/header.component';
import { SidenavComponent } from './core/components/sidenav/sidenav.component';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    MatListModule,
    HeaderComponent,
    SidenavComponent
  ],
  template: `
    <div class="app-container" [class.dark-theme]="isDarkMode">
      @if (authService.isAuthenticated()) {
        <mat-sidenav-container class="sidenav-container">
          <mat-sidenav 
            #sidenav 
            mode="side" 
            [opened]="isSidenavOpen"
            class="app-sidenav">
            <app-sidenav></app-sidenav>
          </mat-sidenav>
          
          <mat-sidenav-content class="main-content">
            <app-header 
              (toggleSidenav)="toggleSidenav()"
              (toggleTheme)="toggleTheme()">
            </app-header>
            
            <main class="page-content animate-fadeIn">
              <router-outlet></router-outlet>
            </main>
          </mat-sidenav-content>
        </mat-sidenav-container>
      } @else {
        <router-outlet></router-outlet>
      }
    </div>
  `,
  styles: [`
    .app-container {
      height: 100vh;
      display: flex;
      flex-direction: column;
    }
    
    .sidenav-container {
      flex: 1;
    }
    
    .app-sidenav {
      width: 280px;
      background: var(--bg-card);
      border-right: 1px solid var(--border-color);
    }
    
    .main-content {
      display: flex;
      flex-direction: column;
      min-height: 100%;
      background: var(--bg-secondary);
    }
    
    .page-content {
      flex: 1;
      padding: 1.5rem;
      overflow-y: auto;
    }
    
    @media (max-width: 768px) {
      .app-sidenav {
        width: 260px;
      }
      
      .page-content {
        padding: 1rem;
      }
    }
  `]
})
export class AppComponent implements OnInit {
  authService = inject(AuthService);
  
  isSidenavOpen = true;
  isDarkMode = false;
  
  ngOnInit(): void {
    // Check for saved theme preference
    const savedTheme = localStorage.getItem('theme');
    this.isDarkMode = savedTheme === 'dark';
    
    // Check for saved sidenav state
    const savedSidenav = localStorage.getItem('sidenavOpen');
    this.isSidenavOpen = savedSidenav !== 'false';
  }
  
  toggleSidenav(): void {
    this.isSidenavOpen = !this.isSidenavOpen;
    localStorage.setItem('sidenavOpen', String(this.isSidenavOpen));
  }
  
  toggleTheme(): void {
    this.isDarkMode = !this.isDarkMode;
    localStorage.setItem('theme', this.isDarkMode ? 'dark' : 'light');
  }
}
