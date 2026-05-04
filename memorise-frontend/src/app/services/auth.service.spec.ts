import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { environment } from '../../environments/environment';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  const routerSpy = { navigate: jasmine.createSpy('navigate') };

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        AuthService,
        { provide: Router, useValue: routerSpy }
      ]
    });
    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('login should store token and user in localStorage', () => {
    const mockResponse = {
      ok: true,
      data: {
        id: 1,
        email: 'jan@example.com',
        firstName: 'Jan',
        lastName: 'Kowalski',
        role: 'student',
        token: 'fake-jwt-token'
      },
      error: null
    };

    service.login('jan@example.com', 'Password123').subscribe(res => {
      expect(res.ok).toBeTrue();
      expect(localStorage.getItem('token')).toBe('fake-jwt-token');
      expect(localStorage.getItem('user')).toContain('Jan');
      expect(service.isLoggedIn()).toBeTrue();
      expect(service.isStudent()).toBeTrue();
    });

    const req = httpMock.expectOne(`${environment.apiUrl}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);
  });

  it('logout should clear localStorage and navigate to login', () => {
    localStorage.setItem('token', 'token');
    localStorage.setItem('user', JSON.stringify({ id: 1, firstName: 'Jan', lastName: 'Kowalski', email: 'jan@example.com', role: 'student', bio: null, enabled: true }));
    service.logout();

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('user')).toBeNull();
    expect(routerSpy.navigate).toHaveBeenCalledWith(['/login']);
  });

  it('should read user from localStorage on init', () => {
    localStorage.setItem('user', JSON.stringify({ id: 1, firstName: 'Anna', lastName: 'Nowak', email: 'anna@example.com', role: 'teacher', bio: null, enabled: true }));
    const newService = TestBed.inject(AuthService);
    expect(newService.user()?.firstName).toBe('Anna');
    expect(newService.isTeacher()).toBeTrue();
  });
});
