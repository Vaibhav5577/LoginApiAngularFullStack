import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ForgotPasswordRequest } from '../../../core/models/forgot-password-request';
import { ResetPasswordRequest } from '../../../core/models/reset-password-request';
import { VerifyOtpRequest } from '../../../core/models/VerifyOtpRequest';
import { interval, Subscription } from 'rxjs';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css'
})
export class ForgotPasswordComponent {

  isOtpSent = false;

  isOtpVerified = false;

  canResendOtp = false;

  remainingSeconds = 60;

  timerSubscription?: Subscription;

  showPassword = false;

  showConfirmPassword = false;

  isSendingOtp = false;

  isVerifyingOtp = false;

  isResettingPassword = false;

  successMessage = '';

  errorMessage = '';

  constructor(private authService: AuthService,private router : Router) { }

  forgotPasswordForm = new FormGroup({

    email: new FormControl('', [
      Validators.required,
      Validators.email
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

  sendOtp(): void {

    if (this.email?.invalid) {

      this.email?.markAsTouched();

      return;
    }

    const request: ForgotPasswordRequest = {

      email: this.email?.value ?? ''

    };

    this.isSendingOtp = true;

    this.authService.forgotPassword(request)
      .subscribe({

        next: () => {

            this.errorMessage = '';

            this.successMessage = 'OTP sent successfully';

            this.isOtpSent = true;

            this.isSendingOtp = false;

            this.startTimer();
        },

        error: error => {

          this.successMessage = '';
          console.error(error);

            console.log('OTP FAILED');

            this.errorMessage =
                error.error?.Message ??
                error.error?.message ??
                'Something went wrong';

            this.isSendingOtp = false;

        }

      });

  }

  verifyOtp(): void {

    this.isVerifyingOtp = true;

    this.errorMessage = '';

    this.successMessage = '';
    
    const request: VerifyOtpRequest = {

      email: this.email?.value ?? '',

      otp: this.otp?.value ?? ''

    };

    this.isVerifyingOtp = true;

    this.authService.verifyOtp(request)
      .subscribe({

        next: () => {

          this.errorMessage = '';

          this.successMessage = 'OTP verified successfully';

          this.isOtpVerified = true;

          this.isVerifyingOtp = false;

        },

        error: error => {

          console.error(error);

          this.errorMessage = error.error?.message ?? 'OTP verification failed';

          this.isVerifyingOtp = false;
        }

      });

  }

  resetPassword(): void {
     
    if (this.newPassword?.value !== this.confirmPassword?.value) {

        this.errorMessage = 'Passwords do not match';

        return;

    }

    this.isResettingPassword = true;

    this.errorMessage = '';

    this.successMessage = '';
    
    const request: ResetPasswordRequest = {

      email: this.email?.value ?? '',

      otp: this.otp?.value ?? '',

      newPassword: this.newPassword?.value ?? '',

      confirmPassword: this.confirmPassword?.value ?? ''

    };

    this.authService.resetPassword(request)
      .subscribe({

        next: () => {

          this.successMessage = 'Password reset successful';

          this.isResettingPassword = false;

          setTimeout(() => {

            this.router.navigate(['/auth/login']);

          }, 2000);

        },

        error: error => {

          console.error(error);

          this.errorMessage = error.error?.message ?? 'Password reset failed';

          this.isResettingPassword = false;

        }

      });

  }

  get formattedTime(): string {

    const minutes = Math.floor(this.remainingSeconds / 60);

    const seconds = this.remainingSeconds % 60;

    return `${minutes.toString().padStart(2,'0')}:${seconds.toString().padStart(2,'0')}`;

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

  get email() {

    return this.forgotPasswordForm.get('email');

  }

  get otp() {

    return this.forgotPasswordForm.get('otp');

  }

  get newPassword() {

    return this.forgotPasswordForm.get('newPassword');

  }

  get confirmPassword() {

    return this.forgotPasswordForm.get('confirmPassword');

  }
}
