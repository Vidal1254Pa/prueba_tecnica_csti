import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-ui-stat-card',
  standalone: true,
  templateUrl: './ui-stat-card.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UiStatCardComponent {
  readonly label = input.required<string>();
  readonly value = input.required<string>();
  readonly detail = input<string>('');
}
