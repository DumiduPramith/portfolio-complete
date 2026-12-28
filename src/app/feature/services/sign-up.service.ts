import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class SignUpService {
  private http = inject(HttpClient);

  register(username: string, email: string, password: string) {
    return this.http.post('/api/register', { username, email, password });
  }
}
