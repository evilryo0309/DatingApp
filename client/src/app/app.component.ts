import { ViewportScroller } from '@angular/common';
import { Component, HostBinding, HostListener, OnInit } from '@angular/core';
import { ActivatedRouteSnapshot, NavigationEnd, Router, Scroll } from '@angular/router';
import { filter } from 'rxjs/operators';
import { hueOf } from './look';
import { User } from './_models/user';
import { AccountService } from './_service/account.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  @HostBinding('style.--h') hue = hueOf(1);

  constructor(private accountService: AccountService, private router: Router, private scroller: ViewportScroller) { }

  ngOnInit() {
    this.setCurrentUser();
    this.router.events.pipe(filter(event => event instanceof NavigationEnd)).subscribe(() => this.takeHueOfPage());
    this.router.events.pipe(filter((event): event is Scroll => event instanceof Scroll && !!event.position))
      .subscribe(({ position }) => setTimeout(() => this.scroller.scrollToPosition(position)));
  }

  private takeHueOfPage() {
    let page: ActivatedRouteSnapshot = this.router.routerState.snapshot.root;
    while (page.firstChild) page = page.firstChild;
    this.hue = hueOf(page.data.member?.id ?? 1);
  }

  setCurrentUser() {
    const user: User = JSON.parse(localStorage.getItem('user'));
    this.accountService.setCurrentUser(user);
  }

  @HostListener('click', ['$event'])
  openNextPageFrom({ clientX, clientY }: MouseEvent) {
    document.documentElement.style.setProperty('--ix', `${clientX}px`);
    document.documentElement.style.setProperty('--iy', `${clientY}px`);
  }
}
