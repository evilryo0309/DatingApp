import { Location } from '@angular/common';
import { HttpClientTestingModule, HttpTestingController, TestRequest } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { AppComponent } from 'src/app/app.component';
import { AppModule } from 'src/app/app.module';
import { Member } from 'src/app/_models/member';

/** The whole client on a page of its own, with a fake API behind it. */
export class OpenApp {
  private readonly api = TestBed.inject(HttpTestingController);

  private constructor(private readonly fixture: ComponentFixture<AppComponent>) { }

  static async at(url: string, signedInAs?: string): Promise<OpenApp> {
    localStorage.removeItem('user');
    if (signedInAs) localStorage.setItem('user', JSON.stringify({ username: signedInAs, token: 'a-token' }));
    TestBed.configureTestingModule({ imports: [AppModule, RouterTestingModule, HttpClientTestingModule] });
    const app = new OpenApp(TestBed.createComponent(AppComponent));
    document.body.append(app.page);
    app.fixture.autoDetectChanges();
    app.fixture.ngZone.run(() => { TestBed.inject(Router).navigateByUrl(url); });
    await app.settle();
    return app;
  }

  get page(): HTMLElement {
    return this.fixture.nativeElement;
  }

  get url(): string {
    return TestBed.inject(Location).path();
  }

  /** Answers the one request waiting at this address. */
  async answer(method: string, url: string, body: unknown, status = 200): Promise<TestRequest> {
    const request = this.api.expectOne({ method, url: `api/${url}` });
    this.fixture.ngZone.run(() => request.flush(body as object, { status, statusText: String(status) }));
    await this.settle();
    return request;
  }

  async press(name: string): Promise<void> {
    const button = Array.from(this.page.querySelectorAll<HTMLElement>('button, a')).find(b => b.textContent.trim() === name);
    if (!button) throw new Error(`No button or link says ${name}`);
    button.click();
    await this.settle();
  }

  async type(field: string, text: string): Promise<void> {
    const input = this.page.querySelector<HTMLInputElement>(`[name=${field}]`);
    input.value = text;
    input.dispatchEvent(new Event('input'));
    await this.settle();
  }

  texts(selector: string): string[] {
    return Array.from(this.page.querySelectorAll(selector)).map(element => element.textContent.trim());
  }

  get toasts(): string[] {
    return Array.from(document.querySelectorAll('.ngx-toastr')).map(toast => toast.textContent.trim());
  }

  private async settle() {
    for (let turn = 0; turn < 4; turn++) {
      await new Promise(resolve => setTimeout(resolve));
      await this.fixture.whenStable();
    }
  }
}

export function aMember(changes: Partial<Member> = {}): Member {
  return {
    id: 4, username: 'ning', knownAs: '寧寧', photoUrl: 'assets/portraits/ning.svg', age: 28, city: '基隆', country: '台灣',
    gender: 'female', created: new Date(), lastActive: new Date(), photos: [],
    introduction: ['我畫雨天。', '我有六把傘。'], lookingFor: ['希望你走路不快。'], interests: [],
    ...changes
  };
}

export function aLetter(changes: object = {}) {
  return { id: 1, sender: 'lin', line: '我有六把傘。', text: '傘我修。', sentAt: '2026-12-20T08:05:00Z', ...changes };
}
