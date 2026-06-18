import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-ui-badge',
  standalone: true,
  templateUrl: './ui-badge.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UiBadgeComponent {
  readonly variant = input<'neutral' | 'success' | 'warning'>('neutral');

  readonly classes = computed(() => {
    switch (this.variant()) {
      case 'success':
        return 'border-emerald-200 bg-emerald-50 text-emerald-700';
      case 'warning':
        return 'border-amber-200 bg-amber-50 text-amber-700';
      default:
        return 'border-slate-200 bg-white text-slate-600';
    }
  });
}
