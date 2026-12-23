import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { combineLatest } from 'rxjs';
import { Member } from 'src/app/_models/member';
import { AccountService } from 'src/app/_service/account.service';
import { MotionService } from 'src/app/_service/motion.service';

@Component({
  selector: 'app-member-detail',
  templateUrl: './member-detail.component.html'
})
export class MemberDetailComponent implements OnInit {
  member: Member;
  parts: { title: string, lines: string[] }[];
  talking: boolean;
  mine: boolean;
  picked: string | null;
  answering: boolean;

  constructor(
    private route: ActivatedRoute, private router: Router, private accountService: AccountService,
    private motion: MotionService, private view: ChangeDetectorRef) { }

  ngOnInit(): void {
    combineLatest([this.route.data, this.accountService.currentUser$]).subscribe(([{ member, messages }, user]) => {
      this.member = member;
      this.parts = [
        { title: '自己', lines: member.introduction ?? [] },
        { title: '想認識', lines: member.lookingFor ?? [] },
        { title: '喜歡', lines: member.interests ?? [] }
      ].filter(part => part.lines.length);
      this.talking = messages.length > 0;
      this.mine = member.username === user?.username;
      this.picked = null;
      this.answering = false;
    });
  }

  answer(line: string) {
    this.picked = line;
    this.view.detectChanges();
    this.motion.show(() => this.answering = true);
  }

  pickAnother() {
    this.motion.show(() => this.answering = false);
  }

  openConversation() {
    this.router.navigate(['/messages', this.member.username]);
  }
}
