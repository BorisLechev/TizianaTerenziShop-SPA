import { AuthService, FacebookLoginProvider, GoogleLoginProvider } from 'angularx-social-login';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { Router } from '@angular/router';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';

import { faCoffee } from '@fortawesome/free-solid-svg-icons';
import { FacebookLoginModel } from '../../shared/models/FacebookLoginModel';
import { GoogleLoginModel } from '../../shared/models/GoogleLoginModel';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit, OnDestroy {
  signInForm;
  faCoffee = faCoffee;
  private signIn$: Subscription;
  private googleUserData: any[] = [];

  constructor(
    private fb: FormBuilder,
    private authService: AuthenticationService,
    private externalAuthService: AuthService,
    private router: Router,
    public activeModal: NgbActiveModal) {}

  ngOnInit() {
    this.signInForm = this.fb.group({
      email: ['', [Validators.required, Validators.pattern(/^(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])$/)]],
      password: ['', [Validators.required, Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d\D]{8,16}$/)]],
    });
  }

  signIn() {
    this.signIn$ = this.authService
      .signIn(this.signInForm.value)
      .subscribe((data) => {
        this.activeModal.close();
        localStorage.setItem('token', data['token']);
        this.router.navigate(['/home']);
      });
  }

  signInWithFacebook(): void {
    this.externalAuthService
      .signIn(FacebookLoginProvider.PROVIDER_ID)
      .then(user => {
        const facebookLoginModel = new FacebookLoginModel(user.authToken);

        this.signIn$ = this.authService.facebookSignIn(facebookLoginModel)
          .subscribe(() => {
            this.activeModal.close();
          });
      });
  }

  signInWithGoogle(): void {
    this.externalAuthService
    .signIn(GoogleLoginProvider.PROVIDER_ID)
    .then(user => {
      // const googleLoginModel = new GoogleLoginModel(user.authToken);
      this.googleUserData.push({
        UserId: user.id,
        Provider: user.provider,
        FirstName: user.firstName,
        LastName: user.lastName,
        EmailAddress: user.email,
        PictureUrl: user.photoUrl
      });

      this.signIn$ = this.authService.googleSignIn(this.googleUserData)
      .subscribe(() => {
        this.googleUserData = [];
        this.activeModal.close();
      });
    });
  }

  get f() {
    return this.signInForm.controls;
  }

  get invalid() {
    return this.signInForm.invalid;
  }

  ngOnDestroy() {
    if (this.signIn$) {
      this.signIn$.unsubscribe();
    }
  }
}
