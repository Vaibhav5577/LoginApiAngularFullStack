export interface ChangePasswordRequest {

  currentPassword: string;

  otp: string;

  newPassword: string;

  confirmPassword: string;

}