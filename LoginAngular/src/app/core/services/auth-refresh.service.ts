import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import { TokenService } from './token.service';
import { RefreshTokenRequest } from '../models/RefreshTokenRequest';
import { LoginResponse } from '../models/login-response';

@Injectable({
  providedIn: 'root'
})
export class AuthRefreshService {

  constructor(private authService: AuthService, private tokenService: TokenService) { }
  
  refreshToken(): Observable<LoginResponse>{
    const request: RefreshTokenRequest = {
      accessToken: this.tokenService.getToken() ?? '',
      refreshToken: this.tokenService.getRefreshToken() ?? ''
    };

    return this.authService.refreshToken(request);
  }
}
