import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap, catchError } from 'rxjs';
import { LoginRequest, LoginResponse, User } from '../models/user.model';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5000/api'; // Hardcoded for debugging
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {
    console.log('🔍 AuthService initialized with API URL:', this.apiUrl);
    console.log('🔍 Environment API URL would be:', environment.apiUrl);
    
    // Check if user is logged in on init
    const token = this.getToken();
    if (token) {
      // Optionally validate token with backend
      this.loadCurrentUser();
    }
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    console.log('🔍 AuthService.login called with:', credentials);
    console.log('🔍 Full API URL:', `${this.apiUrl}/auth/login`);
    
    return this.http.post<LoginResponse>(`${this.apiUrl}/auth/login`, credentials)
      .pipe(
        tap(response => {
          console.log('✅ AuthService.login success:', response);
          this.setToken(response.token);
          this.currentUserSubject.next(response.user);
        }),
        catchError((error: any) => {
          console.error('❌ AuthService.login error:', error);
          console.error('❌ Error status:', error.status);
          console.error('❌ Error message:', error.message);
          console.error('❌ Error details:', error.error);
          throw error;
        })
      );
  }

  logout(): void {
    localStorage.removeItem('token');
    this.currentUserSubject.next(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  setToken(token: string): void {
    localStorage.setItem('token', token);
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  private loadCurrentUser(): void {
    // In real app, fetch user from backend using token
    // For now, mock it
    const mockUser: User = {
      id: 1,
      email: 'admin@example.com',
      name: 'Admin User',
      role: 'Admin'
    };
    this.currentUserSubject.next(mockUser);
  }
}
