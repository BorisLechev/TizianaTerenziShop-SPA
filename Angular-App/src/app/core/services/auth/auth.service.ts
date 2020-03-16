import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Router } from '@angular/router';
import { Store, select } from '@ngrx/store';
import * as jwt_decode from 'jwt-decode';

import { LoginComponent } from 'src/app/components/authentication/login/login.component';
import { RegisterComponent } from 'src/app/components/authentication/register/register.component';
import { AppState } from '../../store/app.state';
import { Authenticate } from '../../store/authentication/authentication.actions';
import AuthenticationDataModel from 'src/app/components/shared/models/AuthenticationDataModel';
import { FacebookLoginModel } from 'src/app/components/shared/models/FacebookLoginModel';
import { GoogleLoginModel } from 'src/app/components/shared/models/GoogleLoginModel';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  private readonly baseUrl = 'https://localhost:44301/api/account/';
  private username: string;
  private isUserAdmin: boolean;
  private isUserAuthenticated: boolean;
  
  constructor(
    private http: HttpClient,
    private router: Router,
    private store: Store<AppState>
    ) {
      this.store.pipe(select(state => state.authentication))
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
              console.error('Invalid token!');
            }
          } catch (err) {
          // tslint:disable-next-line: no-trailing-whitespace
          console.error('Invalid token!');
          }
        }
     }

  get token() {
    return localStorage.getItem('token');
  }

  signUp(creadidentials: RegisterComponent) {
    return this.http.post(this.baseUrl + 'register', creadidentials); // хедърите се закачат в token.interceptor
  }

  signIn(creadidentials: LoginComponent) {
    return this.http.post(this.baseUrl + 'login', creadidentials); // хедърите се закачат в token.interceptor
  }

  facebookSignIn(body: FacebookLoginModel) {
    return this.http.post(this.baseUrl + 'login/external/facebook', body);
  }

  googleSignIn(body: any) {
    return this.http.post(this.baseUrl + 'login/external/google', body[0]);
  }

  // isAuthenticated() {
  //   return window.localStorage.length > 0 && this.token !== null;
  // }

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