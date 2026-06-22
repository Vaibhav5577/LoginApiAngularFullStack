import { Component } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators
} from '@angular/forms';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { RegisterRequest } from '../../../core/models/register-request';
import { Router } from '@angular/router';

  @Component({
    selector: 'app-register',
    standalone: true,
    imports: [
      CommonModule,
      ReactiveFormsModule,
      RouterLink
    ],
    templateUrl: './register.component.html',
    styleUrl: './register.component.css'
  })
  export class RegisterComponent {

    showPassword = false;

    showConfirmPassword = false;

    registerForm = new FormGroup({

      firstName: new FormControl('', [
        Validators.required
      ]),

      lastName: new FormControl('', [
        Validators.required
      ]),

      userEmail: new FormControl('', [
        Validators.required,
        Validators.email
      ]),

      mobileNumber: new FormControl('', [
        Validators.required,
        Validators.maxLength(10)
      ]),

      password: new FormControl('', [
        Validators.required,
        Validators.minLength(6)
      ]),

      confirmPassword: new FormControl('', [
        Validators.required
      ])
    },
      {
      validators:this.passwordMatchValidator()
    });

    constructor(private authService: AuthService, private router:Router) {
    }

    onSubmit(): void {

      if (this.registerForm.invalid) {

        this.registerForm.markAllAsTouched();

        return;
      }

      console.log(this.registerForm.value);

      this.authService
      .register( this.registerForm.value as RegisterRequest)
      .subscribe({

        next: () => {

          alert(
            'Registration Successful'
          );

          this.router.navigate(['/auth/login']);
        },

        error: error => {

          console.error(error);
 
          alert(error.error?.message ?? 'Registration Failed');
        }
      });
    }

    passwordMatchValidator(): ValidatorFn {

      return (control: AbstractControl): ValidationErrors | null => {

        const password = control.get('password')?.value;

        const confirmPassword = control.get('confirmPassword')?.value;

        if (!password || !confirmPassword) {
          return null;
        }

        return password === confirmPassword
          ? null
          : { passwordMismatch: true };
      };
    }
    
    get firstName() {
      return this.registerForm.get('firstName');
    }

    get lastName() {
      return this.registerForm.get('lastName');
    }

    get userEmail() {
      return this.registerForm.get('userEmail');
    }

    get mobileNumber() {
      return this.registerForm.get('mobileNumber');
    }

    get password() {
      return this.registerForm.get('password');
    }

    get confirmPassword() {
      return this.registerForm.get('confirmPassword');
    }
  }