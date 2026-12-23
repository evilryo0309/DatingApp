import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { hueOf } from 'src/app/look';
import { Conversation } from 'src/app/_models/message';

@Component({
  selector: 'app-inbox',
  templateUrl: './inbox.component.html'
})
export class InboxComponent {
  conversations: Conversation[] = this.route.snapshot.data.conversations;
  hueOf = hueOf;

  constructor(private route: ActivatedRoute) { }
}
