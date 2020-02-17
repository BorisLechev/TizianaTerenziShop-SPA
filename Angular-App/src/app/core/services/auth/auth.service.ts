import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Router } from '@angular/router';
import { LoginComponent } from 'src/app/components/authentication/login/login.component';
import { RegisterComponent } from 'src/app/components/authentication/register/register.component';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly baseUrl = 'https://localhost:44301/api/';
  
  constructor(private http: HttpClient, private router: Router) { }

  get token() {
    return localStorage.getItem('token');
  }

  signUp(creadidentials: RegisterComponent) {
    return this.http.post(this.baseUrl + 'account/register', creadidentials); // хедърите се закачат в token.interceptor
  }

  signIn(creadidentials: LoginComponent) {
    return this.http.post(this.baseUrl + 'account/login', creadidentials); // хедърите се закачат в token.interceptor
  }
}