import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { LoginRequest } from '../../../core/models/login-request';
import { TokenService } from '../../../core/services/token.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterLink,CommonModule,ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {

  showPassword = false;

  constructor(
    private authService: AuthService,
    private tokenService:TokenService,
    private router: Router
  ){}

    loginForm = new FormGroup({
        userEmail: new FormControl('',[
          Validators.required,
          Validators.email
        ]),

        password: new FormControl('',[
           Validators.required
        ])

    });

    onSubmit(): void{
        if(this.loginForm.invalid){

          this.loginForm.markAllAsTouched();

          return;
        }

         console.log(this.loginForm.value);

        // Next:
        this.authService.login(this.loginForm.value as LoginRequest)
          .subscribe({

              next: response => {

                  console.log(response);

                  this.tokenService.setToken(response.accessToken);

                  this.tokenService.setRefreshToken(response.refreshToken);

                  alert('Login Successful');
                  this.router.navigate(['/dashboard']);
              },

              error: error => {

                  console.error(error);
                  alert('Login Failed');
              }
          });
    }

     get userEmail() {
      return this.loginForm.get('userEmail');
    }

    get password() {
      return this.loginForm.get('password');
    }

}
