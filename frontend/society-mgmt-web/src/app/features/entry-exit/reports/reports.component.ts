import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule, MatSelectModule, MatFormFieldModule],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1>Entry/Exit Reports</h1>
        <p>Analytics and reports for entry/exit data</p>
      </div>
      
      <!-- Summary Cards -->
      <div class="summary-grid">
        <mat-card class="summary-card">
          <div class="summary-icon today"><mat-icon>today</mat-icon></div>
          <div class="summary-content">
            <span class="value">83</span>
            <span class="label">Today's Activity</span>
          </div>
        </mat-card>
        
        <mat-card class="summary-card">
          <div class="summary-icon week"><mat-icon>date_range</mat-icon></div>
          <div class="summary-content">
            <span class="value">542</span>
            <span class="label">This Week</span>
          </div>
        </mat-card>
        
        <mat-card class="summary-card">
          <div class="summary-icon month"><mat-icon>calendar_month</mat-icon></div>
          <div class="summary-content">
            <span class="value">2,156</span>
            <span class="label">This Month</span>
          </div>
        </mat-card>
        
        <mat-card class="summary-card">
          <div class="summary-icon inside"><mat-icon>home</mat-icon></div>
          <div class="summary-content">
            <span class="value">124</span>
            <span class="label">Currently Inside</span>
          </div>
        </mat-card>
      </div>
      
      <!-- Charts Placeholder -->
      <div class="charts-grid">
        <mat-card class="chart-card">
          <mat-card-header>
            <mat-card-title>Daily Activity</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="chart-placeholder">
              <mat-icon>show_chart</mat-icon>
              <p>Activity chart will appear here</p>
            </div>
          </mat-card-content>
        </mat-card>
        
        <mat-card class="chart-card">
          <mat-card-header>
            <mat-card-title>Entry vs Exit</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="chart-placeholder">
              <mat-icon>pie_chart</mat-icon>
              <p>Entry/Exit distribution chart</p>
            </div>
          </mat-card-content>
        </mat-card>
        
        <mat-card class="chart-card">
          <mat-card-header>
            <mat-card-title>Peak Hours</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="chart-placeholder">
              <mat-icon>bar_chart</mat-icon>
              <p>Peak hours analysis</p>
            </div>
          </mat-card-content>
        </mat-card>
        
        <mat-card class="chart-card">
          <mat-card-header>
            <mat-card-title>Gate Usage</mat-card-title>
          </mat-card-header>
          <mat-card-content>
            <div class="chart-placeholder">
              <mat-icon>donut_large</mat-icon>
              <p>Gate-wise distribution</p>
            </div>
          </mat-card-content>
        </mat-card>
      </div>
    </div>
  `,
  styles: [`
    .page-container { max-width: 1200px; margin: 0 auto; }
    .page-header { margin-bottom: 1.5rem;
      h1 { margin: 0; background: var(--primary-gradient); -webkit-background-clip: text; -webkit-text-fill-color: transparent; }
      p { margin: 0; color: var(--text-secondary); }
    }
    .summary-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 1.5rem; margin-bottom: 1.5rem; }
    .summary-card { border-radius: var(--border-radius-lg); padding: 1.5rem; display: flex; align-items: center; gap: 1rem;
      .summary-icon { width: 56px; height: 56px; border-radius: 14px; display: flex; align-items: center; justify-content: center;
        mat-icon { color: white; font-size: 28px; }
        &.today { background: linear-gradient(135deg, #667eea, #764ba2); }
        &.week { background: linear-gradient(135deg, #48bb78, #38a169); }
        &.month { background: linear-gradient(135deg, #4299e1, #3182ce); }
        &.inside { background: linear-gradient(135deg, #ed8936, #dd6b20); }
      }
      .summary-content { display: flex; flex-direction: column;
        .value { font-size: 1.75rem; font-weight: 700; color: var(--text-primary); }
        .label { font-size: 0.875rem; color: var(--text-secondary); }
      }
    }
    .charts-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 1.5rem; }
    .chart-card { border-radius: var(--border-radius-lg); }
    .chart-placeholder { height: 200px; display: flex; flex-direction: column; align-items: center; justify-content: center; background: var(--bg-secondary); border-radius: var(--border-radius); color: var(--text-muted);
      mat-icon { font-size: 48px; width: 48px; height: 48px; margin-bottom: 1rem; }
    }
    @media (max-width: 768px) {
      .charts-grid { grid-template-columns: 1fr; }
    }
  `]
})
export class ReportsComponent {}
