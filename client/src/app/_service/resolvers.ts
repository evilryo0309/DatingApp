import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, NavigationCancel, NavigationEnd, NavigationError, Resolve, Router } from '@angular/router';
import { EMPTY, Observable } from 'rxjs';
import { catchError, delay, filter, take } from 'rxjs/operators';
import { Member } from '../_models/member';
import { Conversation, Message } from '../_models/message';
import { MembersService } from './members.service';
import { MessagesService } from './messages.service';
import { MotionService } from './motion.service';

/** The error interceptor has already told the reader, so the page they are on stays. */
const orStay = <T>(answer: Observable<T>) => answer.pipe(catchError(() => EMPTY));

@Injectable({ providedIn: 'root' })
export class PageTransition implements Resolve<void> {
  constructor(private router: Router, private motion: MotionService) { }

  resolve(): Promise<void> | void {
    if (!this.router.navigated) return;

    const arrived = this.router.events.pipe(
      filter(event => event instanceof NavigationEnd || event instanceof NavigationCancel || event instanceof NavigationError),
      take(1),
      delay(0)
    ).toPromise();
    return new Promise(leave => this.motion.show(() => {
      leave();
      return arrived;
    }, 'page'));
  }
}

@Injectable({ providedIn: 'root' })
export class MembersResolver implements Resolve<Member[]> {
  constructor(private members: MembersService) { }

  resolve() {
    return orStay(this.members.getMembers());
  }
}

@Injectable({ providedIn: 'root' })
export class MemberResolver implements Resolve<Member> {
  constructor(private members: MembersService) { }

  resolve(route: ActivatedRouteSnapshot) {
    return orStay(this.members.getMember(route.params.username));
  }
}

@Injectable({ providedIn: 'root' })
export class InboxResolver implements Resolve<Conversation[]> {
  constructor(private messages: MessagesService) { }

  resolve() {
    return orStay(this.messages.getInbox());
  }
}

@Injectable({ providedIn: 'root' })
export class ConversationResolver implements Resolve<Message[]> {
  constructor(private messages: MessagesService) { }

  resolve(route: ActivatedRouteSnapshot) {
    return orStay(this.messages.getConversation(route.params.username));
  }
}
