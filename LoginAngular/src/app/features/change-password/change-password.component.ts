import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { interval, Subscription } from 'rxjs';
import { UserServiceService } from '../../core/services/user.service.service';
import { TokenService } from '../../core/services/token.service';
import { ChangePasswordRequest } from '../../core/models/ChangePasswordRequest';
import { VerifyChangePasswordOtpRequest } from '../../core/models/VerifyChangePasswordOtpRequest';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './change-password.component.html',
  styleUrl: './change-password.component.css'
})
export class ChangePasswordComponent {

  isOtpSent = false;

  isOtpVerified = false;

  canResendOtp = false;

  remainingSeconds = 60;

  timerSubscription?: Subscription;

  successMessage = '';

  errorMessage = '';

  isSendingOtp = false;

  isVerifyingOtp = false;

  isChangingPassword = false;

  showCurrentPassword = false;

  showNewPassword = false;

  showConfirmPassword = false;

  changePasswordForm = new FormGroup({

    currentPassword: new FormControl('', [
      Validators.required
    ]),

    otp: new FormControl('', [
      Validators.required,
      Validators.minLength(6),
      Validators.maxLength(6)
    ]),

    newPassword: new FormControl('', [
      Validators.required,
      Validators.minLength(6)
    ]),

    confirmPassword: new FormControl('', [
      Validators.required
    ])

  });

  constructor(private userService: UserServiceService, private tokenService: TokenService, private router: Router) {}

  sendOtp(): void {

    this.isSendingOtp = true;

    this.errorMessage = '';

    this.successMessage = '';

    this.userService.sendChangePasswordOtp()
      .subscribe({

        next: () => {

          this.successMessage = 'OTP sent successfully';

          this.isOtpSent = true;

          this.isSendingOtp = false;

          this.startTimer();

        },

        error: error => {

          this.errorMessage =
            error.error?.Message ??
            'Failed to send OTP';

          this.isSendingOtp = false;

        }

      });
  }

  verifyOtp(): void {

    this.isVerifyingOtp = true;

    const request: VerifyChangePasswordOtpRequest = {

      otp: this.otp?.value ?? ''

    };

    this.userService.verifyChangePasswordOtp(request)
      .subscribe({

        next: () => {

          this.successMessage = 'OTP verified successfully';

          this.errorMessage = '';

          this.isOtpVerified = true;

          this.isVerifyingOtp = false;

        },

        error: error => {

          this.errorMessage =
            error.error?.Message ??
            'OTP verification failed';

          this.isVerifyingOtp = false;

        }

      });
  }

  onSubmit(): void {

    if (this.changePasswordForm.invalid) {

      this.changePasswordForm.markAllAsTouched();

      return;

    }

    this.isChangingPassword = true;

    const request: ChangePasswordRequest = {

      currentPassword: this.currentPassword?.value ?? '',

      otp: this.otp?.value ?? '',

      newPassword: this.newPassword?.value ?? '',

      confirmPassword: this.confirmPassword?.value ?? ''

    };

    this.userService.changePassword(request)
      .subscribe({

        next: () => {

          this.successMessage =
            'Password changed successfully';

          this.errorMessage = '';

          this.isChangingPassword = false;

          this.resetPage();

          setTimeout(() => {

            this.tokenService.clear();

            this.router.navigate(['/auth/login']);

          }, 2000);

        },

        error: error => {

          this.errorMessage =
            error.error?.Message ??
            'Failed to change password';

          this.isChangingPassword = false;

        }

      });

  }

  resetPage(): void {

    this.changePasswordForm.reset();

    this.isOtpSent = false;

    this.isOtpVerified = false;

    this.canResendOtp = false;

    this.remainingSeconds = 60;

    this.timerSubscription?.unsubscribe();
  }

  resendOtp(): void {

    this.sendOtp();

  }

  startTimer(): void {

    this.remainingSeconds = 60;

    this.canResendOtp = false;

    this.timerSubscription?.unsubscribe();

    this.timerSubscription = interval(1000)
      .subscribe(() => {

        this.remainingSeconds--;

        if (this.remainingSeconds <= 0) {

          this.canResendOtp = true;

          this.timerSubscription?.unsubscribe();

        }

      });

  }

  get currentPassword() {

    return this.changePasswordForm.get('currentPassword');

  }

  get otp() {

    return this.changePasswordForm.get('otp');

  }

  get newPassword() {

    return this.changePasswordForm.get('newPassword');

  }

  get confirmPassword() {

    return this.changePasswordForm.get('confirmPassword');

  }
}
