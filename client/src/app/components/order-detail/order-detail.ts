import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { CommitmentService } from '../../services/commitment.service';
import { AuthService } from '../../services/auth.service';
import { Order, Commitment } from '../../models/models';

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './order-detail.html',
  styleUrl: './order-detail.scss'
})
export class OrderDetailComponent implements OnInit {
  order = signal<Order | null>(null);
  loading = signal(true);
  commitQty = 1;
  editingCommitment: number | null = null;
  editForm = { itemsCommitted: 1, itemsPrinted: 0, itemsSent: 0, trackingIds: '' };

  constructor(
    private route: ActivatedRoute,
    private orderService: OrderService,
    private commitmentService: CommitmentService,
    public auth: AuthService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    const id = +this.route.snapshot.params['id'];
    this.loading.set(true);
    this.orderService.getById(id).subscribe({
      next: o => { this.order.set(o); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  get availableItems(): number {
    const o = this.order();
    return o ? o.totalItems - o.itemsTaken : 0;
  }

  get allCommitments(): Commitment[] {
    return this.order()?.commitments ?? [];
  }

  get hasExistingCommitment(): boolean {
    const userId = this.auth.user()?.id;
    return this.allCommitments.some(c => c.userId === userId && !c.isArchived);
  }

  isOwnCommitment(c: Commitment): boolean {
    return c.userId === this.auth.user()?.id;
  }

  screenshotUrl(): string {
    return this.orderService.getScreenshotUrl(this.order()!.id);
  }

  commit(): void {
    const o = this.order();
    if (!o) return;
    this.commitmentService.create(o.id, this.commitQty).subscribe(() => {
      this.commitQty = 1;
      this.load();
    });
  }

  startEdit(c: Commitment): void {
    this.editingCommitment = c.id;
    this.editForm = { itemsCommitted: c.itemsCommitted, itemsPrinted: c.itemsPrinted, itemsSent: c.itemsSent, trackingIds: c.trackingIds ?? '' };
  }

  cancelEdit(): void {
    this.editingCommitment = null;
  }

  saveEdit(c: Commitment): void {
    this.commitmentService.update(c.id, this.editForm).subscribe(() => {
      this.editingCommitment = null;
      this.load();
    });
  }

  archiveCommitment(c: Commitment): void {
    this.commitmentService.toggleArchive(c.id, !c.isArchived).subscribe(() => this.load());
  }
}
