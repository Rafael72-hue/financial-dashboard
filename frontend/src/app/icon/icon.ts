import { Component, input } from '@angular/core';

@Component({
  selector: 'app-icon',
  standalone: true,
  template: `
    <svg
      [class]="iconClass()"
      aria-hidden="true"
      fill="currentColor"
      viewBox="0 0 24 24"
      xmlns="http://www.w3.org/2000/svg"
    >
      <use [attr.href]="'/icons/sprite.svg#' + name()" />
    </svg>
  `,
})
export class Icon {
  name = input.required<string>();

  iconClass = input('w-8 h-8 text-gray-800 dark:text-white');
}
