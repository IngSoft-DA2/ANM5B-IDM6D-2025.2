import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../auth/services/auth.service';
import { TokenStorageService } from '../../auth/services/token-storage.service';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.css'
})
export class DashboardPageComponent {
  constructor(
    private readonly authService: AuthService,
    private readonly tokenStorage: TokenStorageService
  ) {}

  get remainingSeconds(): number {
    return Math.floor(this.tokenStorage.getRemainingMs() / 1000);
  }

  logout(): void {
    this.authService.logout();
  }
}


