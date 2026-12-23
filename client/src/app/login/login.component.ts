import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AccountService } from '../_service/account.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  model: any = {};

  constructor(private accountService: AccountService, private router: Router) { }

  login() {
    this.accountService.login(this.model).subscribe({
      next: () => this.router.navigateByUrl('/members'),
      error: () => { }
    });
  }
}
