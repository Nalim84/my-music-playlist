import { DurationPipe } from './duration.pipe';

describe('DurationPipe', () => {
  const pipe = new DurationPipe();

  it('formats seconds as m:ss', () => {
    expect(pipe.transform(185)).toBe('3:05');
  });

  it('pads seconds with a leading zero', () => {
    expect(pipe.transform(61)).toBe('1:01');
  });

  it('includes hours once it passes 60 minutes', () => {
    expect(pipe.transform(3725)).toBe('1:02:05');
  });

  it('treats null, undefined and negative values as zero', () => {
    expect(pipe.transform(null)).toBe('0:00');
    expect(pipe.transform(undefined)).toBe('0:00');
    expect(pipe.transform(-30)).toBe('0:00');
  });
});