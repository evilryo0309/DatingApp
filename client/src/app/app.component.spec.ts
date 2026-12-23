import { aMember, OpenApp } from 'src/testing/open-app';

const NEWCOMER = {
  introduction: '我只喝冰的。', knownAs: '阿冰', city: '屏東', dateOfBirth: '1999-01-02', username: 'bing', password: 'ice-cold'
};

describe('A visitor', () => {
  it('lands on the headline and a way in', async () => {
    const app = await OpenApp.at('/');

    expect(app.texts('h1')).toEqual(['先讀一句，再接話。']);
    expect(app.page.querySelector('app-login')).not.toBeNull();
    expect(app.page.querySelector('header nav')).toBeNull();
  });

  it('is sent home from a page for members', async () => {
    const app = await OpenApp.at('/members');

    expect(app.url).toBe('/');
    expect(app.toasts).toEqual(['先登入，才讀得到大家寫的話。']);
  });

  it('signs in and reads the members', async () => {
    const app = await OpenApp.at('/');

    await app.type('username', 'lin');
    await app.type('password', 'Pa$$w0rd');
    await app.press('登入');
    await app.answer('POST', 'account/login', { username: 'lin', token: 'a-token' });
    const { request } = await app.answer('GET', 'users', [aMember({ id: 1, username: 'lin', knownAs: '阿岑', city: '台南' }), aMember()]);

    expect(request.headers.get('Authorization')).toBe('Bearer a-token');
    expect(app.url).toBe('/members');
    expect(app.texts('main li b')).toEqual(['阿岑', '寧寧']);
    expect(app.texts('main li small')).toEqual(['你，台南', '28 歲，基隆']);
  });

  it('stays on the form when the password is wrong', async () => {
    const app = await OpenApp.at('/');

    await app.type('username', 'lin');
    await app.type('password', 'nope');
    await app.press('登入');
    await app.answer('POST', 'account/login', '密碼不對。', 401);

    expect(app.toasts).toEqual(['密碼不對。']);
    expect(app.page.querySelector<HTMLInputElement>('[name=username]').value).toBe('lin');
  });

  it('joins with a first line for others to answer', async () => {
    const app = await OpenApp.at('/');

    await app.press('寫一句話加入');
    for (const [field, text] of Object.entries(NEWCOMER)) await app.type(field, text);
    await app.press('加入');
    const { request } = await app.answer('POST', 'account/register', { username: 'bing', token: 'a-token' });

    expect(request.body).toEqual(NEWCOMER);
    await app.answer('GET', 'users', []);
    expect(app.url).toBe('/members');
  });

  it('reads why the join was refused and keeps what was typed', async () => {
    const app = await OpenApp.at('/');

    await app.press('寫一句話加入');
    for (const [field, text] of Object.entries({ ...NEWCOMER, introduction: '  ', city: ' ' })) await app.type(field, text);
    await app.press('加入');
    await app.answer('POST', 'account/register', { errors: { City: ['住的地方不能空白。'], Introduction: ['要寫一句話，別人才能接。'] } }, 400);

    expect(app.toasts).toEqual(['住的地方不能空白。要寫一句話，別人才能接。']);
    expect(app.page.querySelector<HTMLInputElement>('[name=knownAs]').value).toBe('阿冰');
  });

  it('reads why the sign-in was refused', async () => {
    const app = await OpenApp.at('/');

    await app.type('username', ' ');
    await app.type('password', 'ice-cold');
    await app.press('登入');
    await app.answer('POST', 'account/login', { errors: { Username: ['帳號不能空白。'] } }, 400);

    expect(app.toasts).toEqual(['帳號不能空白。']);
  });
});

describe('A member', () => {
  it('signs out to the front page', async () => {
    const app = await OpenApp.at('/not-found', 'lin');

    await app.press('登出');

    expect(app.url).toBe('/');
    expect(localStorage.getItem('user')).toBeNull();
    expect(app.page.querySelector('app-login')).not.toBeNull();
  });

  it('signs in again when the API no longer knows the token', async () => {
    const app = await OpenApp.at('/members', 'lin');

    await app.answer('GET', 'users', null, 401);

    expect(app.toasts).toEqual(['登入過期了，請再登入一次。']);
    expect(app.page.querySelector('app-login')).not.toBeNull();
  });

  it('is told when nobody goes by that name', async () => {
    const app = await OpenApp.at('/members/nobody', 'lin');

    await app.answer('GET', 'users/nobody', null, 404);

    expect(app.url).toBe('/not-found');
    expect(app.texts('h1')).toEqual(['這裡沒有人寫過話。']);
  });
});
