import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Member } from 'src/app/_models/member';
import { AccountService } from 'src/app/_service/account.service';

@Component({
  selector: 'app-member-list',
  templateUrl: './member-list.component.html'
})
export class MemberListComponent {
  members: Member[] = this.route.snapshot.data.members;

  constructor(private route: ActivatedRoute, public accountService: AccountService) { }
}
