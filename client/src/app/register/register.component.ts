import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AccountService } from '../_service/account.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  model: any = {};

  constructor(private accountService: AccountService, private router: Router) { }

  register() {
    this.accountService.register(this.model).subscribe({
      next: () => this.router.navigateByUrl('/members'),
      error: () => { }
    });
  }
}
