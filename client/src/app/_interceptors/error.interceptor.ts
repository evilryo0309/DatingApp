import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { NavigationExtras, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { catchError } from 'rxjs/operators';
import { AccountService } from '../_service/account.service';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {

  constructor(private router: Router, private toastr: ToastrService, private accountService: AccountService) { }

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    return next.handle(request).pipe(
      catchError(error => {
        const reason = typeof error.error === 'string' ? error.error : null;
        switch (error.status) {
          case 400:
            const wrongFields = error.error.errors;
            this.toastr.error(wrongFields ? Object.values(wrongFields).flat().join('') : reason ?? '這個請求有問題。');
            break;
          case 401:
            this.toastr.error(reason ?? '登入過期了，請再登入一次。');
            this.accountService.logout();
            this.router.navigateByUrl('/');
            break;
          case 404:
            this.router.navigateByUrl('/not-found');
            break;
          case 500:
            const navigationExtras: NavigationExtras = { state: { error: error.error } };
            this.router.navigateByUrl('/server-error', navigationExtras);
            break;
          default:
            this.toastr.error('現在連不到伺服器，等一下再試。');
            break;
        }
        return throwError(error);
      })
    );
  }
}
