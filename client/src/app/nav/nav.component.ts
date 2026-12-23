import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AccountService } from '../_service/account.service';

@Component({
  selector: 'app-nav',
  templateUrl: './nav.component.html'
})
export class NavComponent {
  constructor(public accountService: AccountService, private router: Router) { }

  logout() {
    this.accountService.logout();
    this.router.navigateByUrl('/');
  }
}
