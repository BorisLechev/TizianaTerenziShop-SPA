import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Store, select } from '@ngrx/store';
import * as jwt_decode from 'jwt-decode';
import { ToastrService } from 'ngx-toastr';

import { LoginRegisterComponent } from 'src/app/components/authentication/login-register/login-register.component';
import { AppState } from '../../store/app.state';
import { Authenticate, Deauthenticate } from '../../store/authentication/authentication.actions';
import AuthenticationDataModel from 'src/app/components/shared/models/AuthenticationDataModel';
import { FacebookLoginModel } from 'src/app/components/shared/models/FacebookLoginModel';
import { GoogleLoginModel } from 'src/app/components/shared/models/GoogleLoginModel';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  private readonly baseUrl = `${environment.apiBaseUrl}account/`;
  private username: string;
  private isUserAdmin: boolean;
  private isUserAuthenticated: boolean;
  
  constructor(
    private http: HttpClient,
    private router: Router,
    private store: Store<AppState>,
    private toastr: ToastrService
    ) {
      this.store
        .pipe(select(state => state.authentication))
        .subscribe(authentication => {
          this.isUserAdmin = authentication.isAdmin;
          this.isUserAuthenticated = authentication.isAuthenticated;
          this.username = authentication.username;
        });

      if (this.token) {
        const authToken = this.token;

        try {
          const decoded = jwt_decode(authToken);

          if (!this.isTokenExpired(decoded)) {
            let isAdmin = false;

            if (decoded.role === 'Administrator') {
              isAdmin = true;
            }

            const authData = new AuthenticationDataModel(authToken, decoded.unique_name, isAdmin, true);
            this.store.dispatch(new Authenticate(authData));
          } else {
            this.toastr.warning('Invalid token!', 'Please re-login.');
          }
        } catch (err) {
          this.toastr.warning('Invalid token!', 'Please re-login.');
        }
      }
  }

  get token() {
    return localStorage.getItem('token');
  }

  signUp(creadidentials: LoginRegisterComponent) {
    return this.http.post(this.baseUrl + 'register', creadidentials); // хедърите се закачат в token.interceptor
  }

  signIn(creadidentials: LoginRegisterComponent) {
    return this.http.post(this.baseUrl + 'login', creadidentials); // хедърите се закачат в token.interceptor
  }

  facebookSignIn(body: FacebookLoginModel) {
    return this.http.post(this.baseUrl + 'login/external/facebook', body);
  }

  googleSignIn(body: GoogleLoginModel) {
    return this.http.post(this.baseUrl + 'login/external/google', body);
  }

  logout() {
    localStorage.clear();
    this.store.dispatch(new Deauthenticate());
    this.toastr.success('Logout successful!');
    this.router.navigate(['/']);
  }

  isAuthenticated() {
    return this.isUserAuthenticated;
  }

  isAdmin() {
    return this.isUserAdmin;
  }

  getUsername() {
    return this.username;
  }

  private isTokenExpired(token): boolean {
    if (token.exp === undefined) {
      return false;
    }

    const date = new Date(0);
    date.setUTCSeconds(token.exp);

    return !(date.valueOf() > new Date().valueOf());
  }
}