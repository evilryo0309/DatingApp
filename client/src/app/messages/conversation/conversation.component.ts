import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Member } from 'src/app/_models/member';
import { Message } from 'src/app/_models/message';

@Component({
  selector: 'app-conversation',
  templateUrl: './conversation.component.html'
})
export class ConversationComponent {
  member: Member = this.route.snapshot.data.member;
  messages: Message[] = this.route.snapshot.data.messages;

  constructor(private route: ActivatedRoute) { }
}
