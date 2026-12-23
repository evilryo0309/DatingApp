import { hueOf, nameSize } from './look';

describe('A poster', () => {
  it('has a hue far from its neighbours', () => {
    expect([1, 2, 3, 4].map(hueOf)).toEqual([72, 209.5, 347, 124.5]);
  });

  it('fits the name on one line', () => {
    expect(nameSize('寧寧')).toBe(46);
    expect(nameSize('新來的人')).toBe(23);
    expect(nameSize('Bo')).toBe(46);
    expect(nameSize('Alexandria')).toBeCloseTo(13.14, 2);
  });
});
