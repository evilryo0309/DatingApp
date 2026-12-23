import { Component, HostBinding, Input } from '@angular/core';
import { hueOf, nameSize } from 'src/app/look';
import { Member } from 'src/app/_models/member';

@Component({
  selector: 'app-poster',
  templateUrl: './poster.component.html'
})
export class PosterComponent {
  @Input() member: Pick<Member, 'id' | 'knownAs' | 'photoUrl'>;
  @Input() morph = true;

  @HostBinding('style.--h') get hue() {
    return hueOf(this.member.id);
  }

  /** The same poster on the next page grows out of this one. */
  @HostBinding('style.view-transition-name') get transitionName() {
    return this.morph ? `poster-${this.member.id}` : 'none';
  }

  get size() {
    return nameSize(this.member.knownAs);
  }

  get drawing() {
    return `${this.member.photoUrl || 'assets/portraits/someone.svg'}#art`;
  }
}
