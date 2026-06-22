import { Component } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Token } from '@angular/compiler';
import { AuthService } from '../../../core/services/auth.service';
import { ResetPasswordRequest } from '../../../core/models/reset-password-request';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule,RouterLink],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.css'
})
export class ResetPasswordComponent {
  constructor(private authService: AuthService){}
        showPassword = false;
        showConfirmPassword = false;

        resetPasswordForm = new FormGroup({
            token: new FormControl(''),

            newPassword : new FormControl('',[
              Validators.required,
              Validators.minLength(6)
            ]),

            confirmPassword : new FormControl('',[
               Validators.required
            ]),
          },

            {
              validators: this.passwordMatchValidator()
            }
        );

    get token() {
      return this.resetPasswordForm.get('token');
    }

    get newPassword() {
      return this.resetPasswordForm.get('newPassword');
    }

    get confirmPassword() {
      return this.resetPasswordForm.get('confirmPassword');
  }
  
  successMessage = '';
  
  passwordMatchValidator(): ValidatorFn {

    return (control: AbstractControl): ValidationErrors | null => {

      const password = control.get('newPassword');

      const confirmPassword = control.get('confirmPassword');

      if (password?.value !== confirmPassword?.value) {
        return {
          passwordMismatch: true
        };
      }
      return null;
    };
  }

  onSubmit(): void {

    if (this.resetPasswordForm.invalid) {

      this.resetPasswordForm.markAllAsTouched();

      return;
    }

    this.authService.resetPassword(this.resetPasswordForm.value as ResetPasswordRequest)
      .subscribe({

        next: () => {

          this.successMessage = 'Password reset successfully';

      this.resetPasswordForm.reset();
        },

        error: error => {

          console.error(error);

          alert('Password reset failed.');
        }
      });
  }
}
