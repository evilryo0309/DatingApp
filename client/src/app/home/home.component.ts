import { Component } from '@angular/core';
import { AccountService } from '../_service/account.service';
import { MotionService } from '../_service/motion.service';

const CAST = [
  ['lin', '阿岑'], ['mai', '小滿'], ['hao', '阿豪'], ['ning', '寧寧'], ['kuo', '老郭'],
  ['sasa', '莎莎'], ['zhi', '阿智'], ['yun', '雲姐'], ['wen', '阿文'], ['qiao', '小喬']
].map(([username, knownAs], i) => ({ id: i + 1, knownAs, photoUrl: `assets/portraits/${username}.svg` }));

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html'
})
export class HomeComponent {
  joining = false;
  /** Each belt holds its posters twice, so it can roll round without a gap. */
  belts = [CAST.slice(0, 5), CAST.slice(5)].map(half => [...half, ...half]);

  constructor(public accountService: AccountService, private motion: MotionService) { }

  join(joining: boolean) {
    this.motion.show(() => this.joining = joining);
  }
}
