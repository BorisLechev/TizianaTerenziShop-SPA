import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { Router } from '@angular/router';

import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { faCoffee } from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit, OnDestroy {
  signUpForm;
  faCoffee = faCoffee;
  private signUp$: Subscription;

  constructor(
    private fb: FormBuilder,
    private authService: AuthenticationService,
    private router: Router,
    public activeModal: NgbActiveModal) {}

  ngOnInit() {
    this.signUpForm = this.fb.group({
      username: ['', [Validators.required, Validators.pattern(/^[a-zA-Z\d]+([_.\-]?[a-zA-Z\d])*$/), Validators.minLength(2), Validators.maxLength(20)]],
      email: ['', [Validators.required, Validators.pattern(/^(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])$/)]],
      password: ['', [Validators.required, Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d\D]{8,16}$/)]],
      confirmPassword: ['', Validators.required]
    });
  }

  signUp() {
    this.signUp$ = this.authService
      .signUp(this.signUpForm.value)
      .subscribe((data) => {
        this.activeModal.close();
        localStorage.setItem('token', data['token']);
        this.router.navigate(['/home']);
      });
  }

  get f() {
    return this.signUpForm.controls;
  }

  get invalid() {
    return this.signUpForm.invalid;
  }

  ngOnDestroy() {
    if (this.signUp$) {
      this.signUp$.unsubscribe();
    }
  }
}
