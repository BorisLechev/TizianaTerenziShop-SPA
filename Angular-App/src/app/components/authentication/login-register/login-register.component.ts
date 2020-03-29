import { AuthService, FacebookLoginProvider, GoogleLoginProvider } from 'angularx-social-login';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { faCoffee } from '@fortawesome/free-solid-svg-icons';
import { FacebookLoginModel } from '../../shared/models/FacebookLoginModel';
import { GoogleLoginModel } from '../../shared/models/GoogleLoginModel';
import { ModalService } from 'src/app/core/services/modal/modal.service';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';

@Component({
  selector: 'app-login-register',
  templateUrl: './login-register.component.html',
  styleUrls: ['./login-register.component.scss']
})
export class LoginRegisterComponent implements OnInit, OnDestroy {
  signInForm;
  signUpForm;
  faCoffee = faCoffee;
  private signIn$: Subscription;
  private signUp$: Subscription;
  private googleUserData: any[] = [];

  constructor(
    private fb: FormBuilder,
    private authService: AuthenticationService,
    private externalAuthService: AuthService,
    private modalService: ModalService,
    private router: Router,
    private toastr: ToastrService) {}

  ngOnInit() {
    this.signInForm = this.fb.group({
      email: ['', [Validators.required, Validators.pattern(/^(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])$/)]],
      password: ['', [Validators.required, Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d\D]{8,16}$/)]],
    });

    this.signUpForm = this.fb.group({
      username: ['', [Validators.required, Validators.pattern(/^[a-zA-Z\d]+([_.\-]?[a-zA-Z\d])*$/), Validators.minLength(2), Validators.maxLength(20)]],
      email: ['', [Validators.required, Validators.pattern(/^(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])$/)]],
      password: ['', [Validators.required, Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d\D]{8,16}$/)]],
      confirmPassword: ['', Validators.required]
    });

    const signUpButton = document.getElementById('signUp');
    const signInButton = document.getElementById('signIn');
    const container = document.getElementById('container');
    const signUpMobileButton = document.getElementById('signUpMobile');
    const signInMobileButton = document.getElementById('signInMobile');

    signUpButton.addEventListener('click', () => {
      container.classList.add('right-panel-active');
    });

    signInButton.addEventListener('click', () => {
      container.classList.remove('right-panel-active');
    });

    signUpMobileButton.addEventListener('click', () => {
      container.classList.add('right-panel-active');
      document.getElementById('sign-in-container').style.transform = 'translateX(0%) !important';
      // document.getElementById('sign-in-container').style.setAttribute('transform', 'translateX(0%) !important');
    });

    signInMobileButton.addEventListener('click', () => {
      container.classList.remove('right-panel-active');
      // document.getElementById('sign-up-container').style.display = 'none !important';
    });
  }

  signIn() {
    this.signIn$ = this.authService
      .signIn(this.signInForm.value)
      .subscribe((data) => {
        this.modalService.close('authentication-modal');
        localStorage.setItem('token', data['token']);
        this.signInForm.reset();
        this.toastr.success('Successful login.');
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
            this.toastr.success('Successful login.');
            this.modalService.close('authentication-modal');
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
        this.toastr.success('Successful login.');
        this.modalService.close('authentication-modal');
      });
    });
  }

  signUp() {
    this.signUp$ = this.authService
      .signUp(this.signUpForm.value)
      .subscribe((data) => {
        localStorage.setItem('token', data['token']);
        this.signUpForm.reset();
        this.toastr.success('Successful registration.');
        this.modalService.close('authentication-modal');
        this.router.navigate(['/home']);
      });
  }

  get fSignIn() {
    return this.signInForm.controls;
  }

  get invalidSignIn() {
    return this.signInForm.invalid;
  }

  get fSignUp() {
    return this.signUpForm.controls;
  }

  get invalidSignUp() {
    return this.signUpForm.invalid;
  }

  ngOnDestroy() {
    if (this.signIn$) {
      this.signIn$.unsubscribe();
    }

    if (this.signUp$) {
      this.signUp$.unsubscribe();
    }
  }
}
