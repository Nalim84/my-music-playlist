import { Pipe, PipeTransform } from '@angular/core';

/** Converte segundos em m:ss (ou h:mm:ss quando passa de uma hora). */
@Pipe({ name: 'duration' })
export class DurationPipe implements PipeTransform {
  transform(totalSeconds: number | null | undefined): string {
    if (!totalSeconds || totalSeconds < 0) {
      return '0:00';
    }

    const hours = Math.floor(totalSeconds / 3600);
    const minutes = Math.floor((totalSeconds % 3600) / 60);
    const seconds = Math.floor(totalSeconds % 60);
    const paddedSeconds = seconds.toString().padStart(2, '0');

    return hours > 0
      ? `${hours}:${minutes.toString().padStart(2, '0')}:${paddedSeconds}`
      : `${minutes}:${paddedSeconds}`;
  }
}
