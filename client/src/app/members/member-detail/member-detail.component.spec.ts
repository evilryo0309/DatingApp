import { aLetter, aMember, OpenApp } from 'src/testing/open-app';

async function openProfile(member = aMember(), letters: object[] = []) {
  const app = await OpenApp.at(`/members/${member.username}`, 'lin');
  await app.answer('GET', `users/${member.username}`, member);
  await app.answer('GET', `messages/${member.username}`, letters);
  return app;
}

describe('A profile', () => {
  it('offers every line a member wrote to answer', async () => {
    const app = await openProfile();

    expect(app.texts('main h2')).toEqual(['自己', '想認識']);
    expect(app.texts('main section button')).toEqual(['我畫雨天。', '我有六把傘。', '希望你走路不快。']);
  });

  it('sends a letter that answers the picked line, then opens the conversation', async () => {
    const app = await openProfile();

    await app.press('我有六把傘。');
    expect(app.texts('main q')).toEqual(['我有六把傘。']);
    await app.type('text', '傘我修。');
    await app.press('送出');
    const { request } = await app.answer('POST', 'messages/ning', aLetter(), 201);

    expect(request.body).toEqual({ line: '我有六把傘。', text: '傘我修。' });
    await app.answer('GET', 'users/ning', aMember());
    await app.answer('GET', 'messages/ning', [aLetter()]);
    expect(app.url).toBe('/messages/ning');
  });

  it('puts the lines back when another one should be picked', async () => {
    const app = await openProfile();

    await app.press('我畫雨天。');
    await app.press('換一句');

    expect(app.texts('main section button').length).toBe(3);
    expect(app.page.querySelector('textarea')).toBeNull();
  });

  it('keeps the words when the API refuses the letter, and says why', async () => {
    const app = await openProfile();

    await app.press('我畫雨天。');
    await app.type('text', '我也是。');
    await app.press('送出');
    await app.answer('POST', 'messages/ning', '對方沒有寫過這一句。', 400);

    expect(app.toasts).toEqual(['對方沒有寫過這一句。']);
    expect(app.page.querySelector('textarea').value).toBe('我也是。');
    expect(app.url).toBe('/members/ning');
  });

  it('will not send an empty letter', async () => {
    const app = await openProfile();

    await app.press('我畫雨天。');
    await app.type('text', '  ');

    expect(app.page.querySelector<HTMLButtonElement>('form button').disabled).toBeTrue();
  });

  it('leads to the conversation once there is one', async () => {
    const app = await openProfile(aMember(), [aLetter()]);

    expect(app.page.querySelector('main a[href="/messages/ning"]')).not.toBeNull();
  });

  it('shows a member their own lines without offering to answer them', async () => {
    const app = await openProfile(aMember({ id: 1, username: 'lin', knownAs: '阿岑' }));

    expect(app.page.textContent).toContain('我有六把傘。');
    expect(app.texts('main section button')).toEqual([]);
  });

  it('says so when a member has written nothing yet', async () => {
    const app = await openProfile(aMember({ introduction: null, lookingFor: null, interests: null }));

    expect(app.page.textContent).toContain('寧寧還沒有寫任何一句話，所以現在沒有地方可以接。');
  });
});
