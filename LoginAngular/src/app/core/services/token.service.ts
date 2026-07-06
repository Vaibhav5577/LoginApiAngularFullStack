import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TokenService {

  constructor() { }
setToken(token: string): void {

    localStorage.setItem('accessToken',token);
  }

  getToken(): string | null {

    return localStorage.getItem('accessToken');
  }

  setRefreshToken(refreshToken: string): void {

    localStorage.setItem('refreshToken',refreshToken
    );
  }

  getRefreshToken():string | null {

    return localStorage.getItem('refreshToken');
  }

  clear(): void {

    localStorage.removeItem('accessToken');

    localStorage.removeItem('refreshToken');

  }

  isLoggedIn(): boolean {

    return !!this.getToken();
  }
}
