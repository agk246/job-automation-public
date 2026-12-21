import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  template: `
    <footer class="footer">
      <span>&copy; {{ year }} Job Automation. All rights reserved.</span>
    </footer>
  `,
  styles: [`
    .footer {
      text-align: center;
      padding: 0.75rem;
      background: #1e1e2e;
      color: #888;
      font-size: 0.8rem;
    }
  `],
})
export class FooterComponent {
  readonly year = new Date().getFullYear();
}
