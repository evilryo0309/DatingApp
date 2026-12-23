import { Injectable, NgZone } from '@angular/core';

type ViewTransition = { ready: Promise<void>, finished: Promise<void> };
type TransitionDocument = Document & { startViewTransition?(change: () => unknown): ViewTransition };

@Injectable({
  providedIn: 'root'
})
export class MotionService {
  constructor(private zone: NgZone) { }

  /** Makes a change to the page, moving from the old view to the new one where the browser can. */
  show(change: () => unknown, kind = 'change') {
    const page = document as TransitionDocument;
    const update = () => this.zone.run(change);
    if (!page.startViewTransition || matchMedia('(prefers-reduced-motion: reduce)').matches) return void update();

    page.documentElement.dataset.move = kind;
    const transition = page.startViewTransition(update);
    transition.ready.catch(() => { });
    transition.finished.catch(() => { });
  }
}
