import { Component } from '@angular/core';

@Component({
  selector: 'app-layout',
  standalone: false,
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss'
})

export class LayoutComponent {
menuItems = [
    { icon: 'home', label: 'Home', route: 'dashboard' },
    { icon: 'handshake', label: 'Partners', route: 'partners' },
    { icon: 'book', label: 'Training', route: 'training' },
    { icon: 'event', label: 'Events', route: 'event' },
    { icon: 'help', label: 'Support', route: 'support' },
  ];
}
