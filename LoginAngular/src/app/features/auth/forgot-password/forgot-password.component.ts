import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ForgotPasswordRequest } from '../../../core/models/forgot-password-request';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css'
})
export class ForgotPasswordComponent {

  constructor(private authService: AuthService) { }
  
  successMessage = '';

  forgotPasswordForm = new FormGroup({
    email: new FormControl('', [
      Validators.required,
      Validators.email
    ])
  });

   get email() {
    return this.forgotPasswordForm.get('email');
  }

  onSubmit(): void {

    if (this.forgotPasswordForm.invalid) {

      this.forgotPasswordForm.markAllAsTouched();

      return;
    }

    this.authService.forgotPassword(this.forgotPasswordForm.value as ForgotPasswordRequest)
      .subscribe({

        next: () => {
          this.successMessage = 'Password reset link sent successfully.';
          alert('Password reset token generated.');
          this.forgotPasswordForm.reset();
        },

        error: (error) => {

          console.error(error);

          alert('Failed to generate password reset token.');
        }
      });
  }
}
