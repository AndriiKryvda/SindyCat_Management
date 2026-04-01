import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { AuthService } from '../../services/auth.service';
import { Order } from '../../models/models';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './order-list.html',
  styleUrl: './order-list.scss'
})
export class OrderListComponent implements OnInit {
  inactive = false;
  orders = signal<Order[]>([]);
  loading = signal(true);

  constructor(
    private orderService: OrderService,
    public auth: AuthService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.inactive = !!this.route.snapshot.data['inactive'];
    this.load();
  }

  load(): void {
    this.loading.set(true);
    const obs = this.inactive
      ? this.orderService.getInactive()
      : this.orderService.getActive();
    obs.subscribe({
      next: data => { this.orders.set(data); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  hide(order: Order): void {
    this.orderService.hide(order.id).subscribe(() => this.load());
  }

  restore(order: Order): void {
    this.orderService.restore(order.id).subscribe(() => this.load());
  }

  screenshotUrl(order: Order): string {
    return this.orderService.getScreenshotUrl(order.id);
  }

  get authToken(): string | null {
    return this.auth.token;
  }
}
