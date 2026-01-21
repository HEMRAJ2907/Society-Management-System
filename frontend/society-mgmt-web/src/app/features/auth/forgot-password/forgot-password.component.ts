import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <div class="auth-container">
      <div class="auth-background">
        <div class="gradient-overlay"></div>
      </div>
      
      <div class="auth-content animate-fadeIn">
        <div class="auth-card glass">
          <div class="auth-logo">
            <div class="logo-icon">
              <mat-icon>lock_reset</mat-icon>
            </div>
            <h1>Reset Password</h1>
            <p>Enter your email to receive a reset link</p>
          </div>
          
          <form class="auth-form">
            <mat-form-field appearance="outline">
              <mat-label>Email</mat-label>
              <input matInput type="email" placeholder="Enter your email">
              <mat-icon matPrefix>email</mat-icon>
            </mat-form-field>
            
            <button mat-raised-button color="primary" type="submit" class="submit-btn">
              <mat-icon>send</mat-icon>
              <span>Send Reset Link</span>
            </button>
          </form>
          
          <div class="auth-footer">
            <p>Remember your password? <a routerLink="/auth/login">Sign In</a></p>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .auth-container {
      min-height: 100vh;
      display: flex;
      align-items: center;
      justify-content: center;
      position: relative;
    }
    
    .auth-background {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: var(--primary-gradient);
    }
    
    .gradient-overlay {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      background: linear-gradient(135deg, rgba(102, 126, 234, 0.9) 0%, rgba(118, 75, 162, 0.9) 100%);
    }
    
    .auth-content {
      position: relative;
      z-index: 1;
      width: 100%;
      max-width: 420px;
      padding: 1rem;
    }
    
    .auth-card {
      background: rgba(255, 255, 255, 0.95);
      border-radius: var(--border-radius-xl);
      padding: 2.5rem;
      box-shadow: var(--shadow-xl);
    }
    
    .auth-logo {
      text-align: center;
      margin-bottom: 2rem;
      
      .logo-icon {
        width: 72px;
        height: 72px;
        margin: 0 auto 1rem;
        border-radius: 20px;
        background: var(--primary-gradient);
        display: flex;
        align-items: center;
        justify-content: center;
        
        mat-icon {
          color: white;
          font-size: 40px;
          width: 40px;
          height: 40px;
        }
      }
      
      h1 {
        font-size: 1.75rem;
        margin: 0 0 0.5rem;
        background: var(--primary-gradient);
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
        background-clip: text;
      }
      
      p {
        margin: 0;
        color: var(--text-secondary);
      }
    }
    
    .auth-form {
      display: flex;
      flex-direction: column;
      gap: 1rem;
      
      mat-form-field {
        width: 100%;
      }
    }
    
    .submit-btn {
      height: 50px;
      font-size: 1rem;
      font-weight: 600;
      border-radius: var(--border-radius);
      background: var(--primary-gradient);
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 0.5rem;
    }
    
    .auth-footer {
      text-align: center;
      margin-top: 1.5rem;
      padding-top: 1.5rem;
      border-top: 1px solid var(--border-color);
      
      p {
        margin: 0;
        color: var(--text-secondary);
      }
      
      a {
        color: var(--primary-color);
        font-weight: 600;
      }
    }
  `]
})
export class ForgotPasswordComponent {}
