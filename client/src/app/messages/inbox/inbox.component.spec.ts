import { aLetter, aMember, OpenApp } from 'src/testing/open-app';

describe('The inbox', () => {
  it('lists each conversation with its latest letter and whose turn it is', async () => {
    const app = await OpenApp.at('/messages', 'lin');
    await app.answer('GET', 'messages', [
      { with: aMember(), latest: aLetter({ sender: 'ning', text: '六把都可以？' }) },
      { with: aMember({ id: 2, username: 'mai', knownAs: '小滿' }), latest: aLetter({ text: '我也常常拆開重來。' }) }
    ]);

    expect(app.texts('main li h2')).toEqual(['寧寧', '小滿']);
    expect(app.texts('main li p')).toEqual(['六把都可以？', '我也常常拆開重來。']);
    expect(app.texts('main li mark')).toEqual(['換你接話']);
    expect(app.page.querySelector('main li a').getAttribute('href')).toBe('/messages/ning');
  });

  it('points to the members when it is empty', async () => {
    const app = await OpenApp.at('/messages', 'lin');
    await app.answer('GET', 'messages', []);

    expect(app.page.querySelector('main a[href="/members"]')).not.toBeNull();
  });
});
