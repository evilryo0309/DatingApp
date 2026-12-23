import { Component, ElementRef, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { Message } from 'src/app/_models/message';
import { MessagesService } from 'src/app/_service/messages.service';

@Component({
  selector: 'app-composer',
  templateUrl: './composer.component.html'
})
export class ComposerComponent implements OnInit {
  @Input() to: string;
  @Input() line: string | null = null;
  @Output() sent = new EventEmitter<Message>();
  @ViewChild('words', { static: true }) words: ElementRef<HTMLTextAreaElement>;

  text = '';
  sending = false;

  constructor(private messages: MessagesService) { }

  ngOnInit(): void {
    if (this.line) this.words.nativeElement.focus();
  }

  send() {
    this.sending = true;
    this.messages.send(this.to, this.text, this.line).subscribe({
      next: message => {
        this.sending = false;
        this.text = '';
        this.sent.emit(message);
      },
      error: () => this.sending = false
    });
  }
}
