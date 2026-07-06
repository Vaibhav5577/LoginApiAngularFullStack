import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserProfile } from '../models/user-profile';
import { UpdateUserRequest } from '../models/update-user-request';
import { ChangePasswordRequest } from '../models/ChangePasswordRequest';
import { VerifyChangePasswordOtpRequest } from '../models/VerifyChangePasswordOtpRequest';

@Injectable({
  providedIn: 'root'
})
export class UserServiceService {

  private apiUrl = 'https://localhost:7184/api/user';

  constructor(private http: HttpClient) { }
  
  getProfile(): Observable<UserProfile>{
    return this.http.get<UserProfile>(`${this.apiUrl}/profile`);
  }

  updateProfile(request: UpdateUserRequest) {
    return this.http.put(`${this.apiUrl}/profile`, request);
  }

  sendChangePasswordOtp() {
    return this.http.post(`${this.apiUrl}/change-password/send-otp`,{});
  }

  verifyChangePasswordOtp(request: VerifyChangePasswordOtpRequest) {
    return this.http.post(`${this.apiUrl}/change-password/verify-otp`,request);
  }

  changePassword(request: ChangePasswordRequest) {
    return this.http.post(`${this.apiUrl}/change-password`,request);
  }
}
