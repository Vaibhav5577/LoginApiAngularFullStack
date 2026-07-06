import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, retry } from 'rxjs';
import { RegisterRequest } from '../models/register-request';
import { LoginRequest } from '../models/login-request';
import { LoginResponse } from '../models/login-response';
import { ForgotPasswordRequest } from '../models/forgot-password-request';
import { ResetPasswordRequest } from '../models/reset-password-request';
import { VerifyOtpRequest } from '../models/VerifyOtpRequest';
import { RefreshTokenRequest } from '../models/RefreshTokenRequest';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'https://localhost:7184/api/auth';

  constructor(private http:HttpClient) { }

  register(request:RegisterRequest):Observable<any>{
        return this.http.post(`${this.apiUrl}/register`,request);
  }

  login(request: LoginRequest){
        return this.http.post<LoginResponse>(`${this.apiUrl}/login`,request);
  }

  forgotPassword(request : ForgotPasswordRequest){
        return this.http.post(`${this.apiUrl}/forgot-password`,request);
  }

  resetPassword(request: ResetPasswordRequest){
    return this.http.post(`${this.apiUrl}/reset-password`,request);
  }

  verifyOtp(request: VerifyOtpRequest) {
    return this.http.post(`${this.apiUrl}/verify-otp`,request);
  }


  refreshToken(request: RefreshTokenRequest){
    return this.http.post<LoginResponse>(`${this.apiUrl}/refresh-token`,request);
  }

}
