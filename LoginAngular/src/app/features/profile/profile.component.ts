import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormGroup, FormControl,ReactiveFormsModule,Validators } from '@angular/forms';
import { UserServiceService } from '../../core/services/user.service.service';  
import { UserProfile } from '../../core/models/user-profile';
import { UpdateUserRequest } from '../../core/models/update-user-request';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.css'
})
export class ProfileComponent implements OnInit {

  profile?: UserProfile;

  isLoading = true;

  isEditMode = false;

  profileForm = new FormGroup({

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
      Validators.required
    ])

  });

  constructor( private userService: UserServiceService) { }

  ngOnInit(): void {

    this.loadProfile();

  }

  loadProfile(): void {

    this.userService.getProfile()
      .subscribe({

        next: response => {

          this.profile = response;
          console.log('PROFILE LOADED', response);

          this.profileForm.patchValue({

            firstName: response.firstName,

            lastName: response.lastName,

            userEmail: response.userEmail,

            mobileNumber: response.mobileNumber

          });

          this.isLoading = false;

        },

        error: error => {

          console.error(error);

          this.isLoading = false;

        }

      });

  }

  editProfile(): void {

  if (!this.profile) {
    return;
  }

  this.profileForm.patchValue({

    firstName: this.profile.firstName,

    lastName: this.profile.lastName,

    userEmail: this.profile.userEmail,

    mobileNumber: this.profile.mobileNumber

  });

  this.isEditMode = true;

}

 cancelEdit(): void {

  this.isEditMode = false;

  this.profileForm.reset();

}

  onSubmit(): void {

    if (this.profileForm.invalid) {

      this.profileForm.markAllAsTouched();

      return;

    }

    this.userService.updateProfile(
      this.profileForm.value as UpdateUserRequest
    )
    .subscribe({

      next: () => {

        alert('Profile updated successfully');

        this.isEditMode = false;

        this.loadProfile();

      },

      error: error => {

        console.error(error);

      }

    });

  }

}