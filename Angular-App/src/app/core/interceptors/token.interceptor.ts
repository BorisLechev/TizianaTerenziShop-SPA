import * as jwt_decode from 'jwt-decode'
import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpResponse } from '@angular/common/http';
import { AuthenticationService } from '../services/authentication/authentication.service';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { Authenticate } from '../store/authentication/authentication.actions';
import AuthenticationDataModel from 'src/app/components/shared/models/AuthenticationDataModel';
import { Store, select } from '@ngrx/store';
import { AppState } from '../store/app.state';

@Injectable({
  providedIn: 'root'
})
export class TokenInterceptor implements HttpInterceptor {
  private token: string;

  constructor(
    private authService: AuthenticationService,
    private store: Store<AppState>) {
      this.store.pipe(select(state => state.authentication.token))
        .subscribe(data => this.token = data);
    }

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    if (req.url.endsWith('/api/account/login')
         || req.url.endsWith('/api/account/register')
         || req.url.endsWith('/api/account/login/external/facebook')
         || req.url.endsWith('/api/account/login/external/google')
         || req.url.endsWith('/products/all')
         || req.url.endsWith('/productTypes/all')
         || req.url.endsWith('/fragranceGroups/all')
         || req.url.endsWith('/notes/all')) {
      req = req.clone({
        setHeaders: {
          'Content-Type': 'application/json'
        }
      });
    } else {
      req = req.clone({
          setHeaders: {
              Authorization: `Bearer ${this.token}`,
              'Content-Type': 'application/json'
          }
      });
    }

    return next
      .handle(req)
      .pipe(tap((res: HttpEvent<any>) => {
        if (res instanceof HttpResponse
          && (req.url.endsWith('/api/account/login')
          || req.url.endsWith('/api/account/register')
          || req.url.endsWith('/api/account/login/external/facebook')
          || req.url.endsWith('/api/account/login/external/google'))) {

          this.saveToken(res.body);
        }
      }));
  }

  private saveToken(data) {
    if (this.decodeToken(data.token)) {
      const authtoken = data.token;

      localStorage.setItem('token', authtoken);
    }
  }

  private decodeToken(token) {
    try {
      const decoded = jwt_decode(token);
      let isAdmin = false;

      if (decoded.role === 'Administrator') {
        isAdmin = true;
      }

      const authData = new AuthenticationDataModel(token, decoded.unique_name, isAdmin, true);

      this.store.dispatch(new Authenticate(authData));
      
      return true;
    } catch {
      return false;
    }
  }
}
