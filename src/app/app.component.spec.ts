import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { AppComponent } from './app.component';
import { routes } from './app.routes';
import { authInterceptor } from './shared/interceptors/auth.interceptor';
import { AuthCheckService } from './shared/services/auth-check.service';

const token = (exp: number) => `h.${btoa(JSON.stringify({ exp }))}.s`;
const now = () => Math.floor(Date.now() / 1000);

describe('login handling', () => {
  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [
        provideRouter(routes),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
  });
  afterEach(() => localStorage.clear());

  it('shows the menu only when logged in', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('app-toolbar')).toBeNull();

    TestBed.inject(AuthCheckService).isLoggedIn.set(true);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('app-toolbar')).not.toBeNull();
  });

  it('sends a logged out visitor to the login page', async () => {
    const router = TestBed.inject(Router);
    await router.navigateByUrl('/about');
    await TestBed.createComponent(AppComponent).whenStable();
    expect(router.url).toBe('/login');
  });

  it('rejects expired and broken tokens', () => {
    const auth = TestBed.inject(AuthCheckService);
    localStorage.setItem('token', token(now() - 1));
    expect(auth.checkAuth()).toBeFalse();
    localStorage.setItem('token', 'broken');
    expect(auth.checkAuth()).toBeFalse();
    localStorage.setItem('token', token(now() + 60));
    expect(auth.checkAuth()).toBeTrue();
  });

  it('sends the token only to the api and logs out on 401', () => {
    const value = token(now() + 60);
    localStorage.setItem('token', value);
    const http = TestBed.inject(HttpClient);
    const backend = TestBed.inject(HttpTestingController);

    http.get('https://example.com/').subscribe();
    const other = backend.expectOne('https://example.com/');
    expect(other.request.headers.has('Authorization')).toBeFalse();

    http.get('/api/admin/home/retrieve').subscribe();
    const own = backend.expectOne('/api/admin/home/retrieve');
    expect(own.request.headers.get('Authorization')).toBe(`Bearer ${value}`);
    own.flush(null, { status: 401, statusText: 'Unauthorized' });
    expect(localStorage.getItem('token')).toBeNull();
    expect(TestBed.inject(AuthCheckService).isLoggedIn()).toBeFalse();
  });
});
