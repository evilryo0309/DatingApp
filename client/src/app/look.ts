const FULL_WIDTH = /[\u2e80-\uffef]/;

export function hueOf(id: number): number {
  return (72 + (id - 1) * 137.5) % 360;
}

/** The size, in percent of a poster's width, at which a name fills one line of it. */
export function nameSize(name: string): number {
  const ems = [...name].reduce((sum, letter) => sum + (FULL_WIDTH.test(letter) ? 1 : 0.7), 0);
  return Math.min(46, 92 / ems);
}
