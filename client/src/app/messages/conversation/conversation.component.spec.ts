import { aLetter, aMember, OpenApp } from 'src/testing/open-app';

async function openConversation(letters: object[]) {
  const app = await OpenApp.at('/messages/ning', 'lin');
  await app.answer('GET', 'users/ning', aMember());
  await app.answer('GET', 'messages/ning', letters);
  return app;
}

describe('A conversation', () => {
  it('shows the letters in order, with the line the first one answers', async () => {
    const app = await openConversation([aLetter(), aLetter({ id: 2, sender: 'ning', line: null, text: '六把都可以？' })]);

    expect(app.texts('main li q')).toEqual(['我有六把傘。']);
    expect(app.texts('main li p')).toEqual(['傘我修。', '六把都可以？']);
    expect(app.texts('main li.mine p')).toEqual(['傘我修。']);
  });

  it('goes on without a line', async () => {
    const app = await openConversation([aLetter()]);

    await app.type('text', '先修藍色那把。');
    await app.press('送出');
    const { request } = await app.answer('POST', 'messages/ning', aLetter({ id: 2, line: null, text: '先修藍色那把。' }), 201);

    expect(request.body).toEqual({ line: null, text: '先修藍色那把。' });
    expect(app.texts('main li p')).toEqual(['傘我修。', '先修藍色那把。']);
    expect(app.page.querySelector('textarea').value).toBe('');
  });

  it('sends the reader to the lines when nobody has written yet', async () => {
    const app = await openConversation([]);

    expect(app.page.querySelector('textarea')).toBeNull();
    expect(app.page.querySelector('main p a[href="/members/ning"]')).not.toBeNull();
  });
});
