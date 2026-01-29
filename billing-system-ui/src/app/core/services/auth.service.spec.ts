import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { LoginRequest, LoginResponse, User } from '../models/user.model';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let routerSpy: jasmine.SpyObj<Router>;

  const mockUser: User = {
    id: 1,
    email: 'admin@example.com',
    name: 'Admin User',
    role: 'Admin'
  };

  const mockLoginResponse: LoginResponse = {
    token: 'test-token',
    user: mockUser
  };

  beforeEach(() => {
    const spy = jasmine.createSpyObj('Router', ['navigate']);

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        AuthService,
        { provide: Router, useValue: spy }
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    routerSpy = TestBed.inject(Router) as jasmine.SpyObj<Router>;
    
    // Clear localStorage before each test
    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should login successfully and store token', () => {
    const loginRequest: LoginRequest = {
      email: 'admin@example.com',
      password: 'admin123'
    };

    service.login(loginRequest).subscribe(response => {
      expect(response).toEqual(mockLoginResponse);
    });

    const req = httpMock.expectOne('http://localhost:5000/api/auth/login');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(loginRequest);
    req.flush(mockLoginResponse);

    // Verify token is stored
    expect(service.getToken()).toBe('test-token');
    
    // Verify current user is set
    service.currentUser$.subscribe(user => {
      expect(user).toEqual(mockUser);
    });
  });

  it('should handle login error', () => {
    const loginRequest: LoginRequest = {
      email: 'invalid@example.com',
      password: 'wrongpassword'
    };

    service.login(loginRequest).subscribe({
      next: () => fail('should have failed'),
      error: (error) => {
        expect(error).toBeTruthy();
      }
    });

    const req = httpMock.expectOne('http://localhost:5000/api/auth/login');
    req.flush('Unauthorized', { status: 401, statusText: 'Unauthorized' });

    // Verify token is not stored
    expect(service.getToken()).toBeNull();
  });

  it('should logout and clear token', () => {
    // Set up initial state
    service.setToken('test-token');
    expect(service.getToken()).toBe('test-token');

    service.logout();

    expect(service.getToken()).toBeNull();
    
    service.currentUser$.subscribe(user => {
      expect(user).toBeNull();
    });

    expect(routerSpy.navigate).toHaveBeenCalledWith(['/login']);
  });

  it('should return authentication status correctly', () => {
    expect(service.isAuthenticated()).toBeFalse();

    service.setToken('test-token');
    expect(service.isAuthenticated()).toBeTrue();

    service.logout();
    expect(service.isAuthenticated()).toBeFalse();
  });

  it('should initialize with existing token from localStorage', () => {
    localStorage.setItem('token', 'existing-token');

    // Create new service instance to test initialization
    const newService = TestBed.inject(AuthService);
    
    expect(newService.getToken()).toBe('existing-token');
  });

  it('should set and get token correctly', () => {
    const testToken = 'test-jwt-token';
    
    service.setToken(testToken);
    expect(service.getToken()).toBe(testToken);
    
    expect(localStorage.getItem('token')).toBe(testToken);
  });

  it('should handle null token in localStorage', () => {
    expect(service.getToken()).toBeNull();
    expect(service.isAuthenticated()).toBeFalse();
  });
});
