import { Directive, ElementRef, Renderer2 } from '@angular/core';
import { debounceTime, fromEvent, Subscription } from 'rxjs';

@Directive({
  selector: '[appScreenSize]',
  standalone: true,
})
export class ScreenSizeDirective {
  private subscription!: Subscription;
  private currentSize!: string;
  constructor(private el: ElementRef, private renderer: Renderer2) {}
  ngOnInit() {
    this.subscription = fromEvent(window, 'resize')
      .pipe(debounceTime(100))
      .subscribe(() => this.updateClass());

    this.updateClass();
  }

  private updateClass(): void {
    const newSize = this.detectScreenSize();

    if (this.currentSize !== newSize) {
      // Remove old class
      if (this.currentSize) {
        this.renderer.removeClass(
          this.el.nativeElement,
          `screen-${this.currentSize}`
        );
      }

      // Add new class
      this.renderer.addClass(this.el.nativeElement, `screen-${newSize}`);
      this.currentSize = newSize;
    }
  }

  private detectScreenSize(): string {
    const width = window.innerWidth;

    if (width < 576) {
      return 'xs';
    } else if (width >= 576 && width < 768) {
      return 'sm';
    } else if (width >= 768 && width < 992) {
      return 'md';
    } else if (width >= 992 && width < 1200) {
      return 'lg';
    } else {
      return 'xl';
    }
  }

  ngOnDestroy() {
    if (this.subscription) {
      this.subscription.unsubscribe();
    }
  }
}
