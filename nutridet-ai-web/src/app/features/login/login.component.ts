import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { environment } from '../../../environments/environment';

interface LoginResponse {
  token: string;
}

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  email = '';
  password = '';
  error = '';
  isLoading = false;

  constructor(private readonly http: HttpClient, private readonly router: Router) {}

  login(): void {
    this.error = '';
    if (!this.email || !this.password) {
      this.error = 'Vui lòng nhập đầy đủ thông tin';
      return;
    }

    this.isLoading = true;
    this.http.post<LoginResponse>(`${environment.apiUrl}/login`, {
      email: this.email,
      password: this.password
    }).subscribe({
      next: (response) => {
        localStorage.setItem('token', response.token);
        this.email = '';
        this.password = '';
        this.isLoading = false;
        this.router.navigate(['/']);
      },
      error: (err: { status?: number }) => {
        this.error = err.status === 401
          ? 'Sai tài khoản hoặc mật khẩu'
          : 'Có lỗi xảy ra, thử lại sau';
        this.password = '';
        this.isLoading = false;
      }
    });
  }
}
