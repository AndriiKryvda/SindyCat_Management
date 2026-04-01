import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CommitmentService } from '../../services/commitment.service';
import { Commitment } from '../../models/models';

@Component({
  selector: 'app-my-commitments',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './my-commitments.html',
  styleUrl: './my-commitments.scss'
})
export class MyCommitmentsComponent implements OnInit {
  commitments = signal<Commitment[]>([]);
  loading = signal(true);
  showArchived = false;
  editingId: number | null = null;
  editForm = { itemsPrinted: 0, itemsSent: 0, trackingIds: '' };

  constructor(private commitmentService: CommitmentService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.commitmentService.getMine(this.showArchived).subscribe({
      next: data => { this.commitments.set(data); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  toggleView(): void {
    this.showArchived = !this.showArchived;
    this.editingId = null;
    this.load();
  }

  archive(c: Commitment): void {
    this.commitmentService.toggleArchive(c.id, true).subscribe(() => this.load());
  }

  unarchive(c: Commitment): void {
    this.commitmentService.toggleArchive(c.id, false).subscribe(() => this.load());
  }

  startEdit(c: Commitment): void {
    this.editingId = c.id;
    this.editForm = { itemsPrinted: c.itemsPrinted, itemsSent: c.itemsSent, trackingIds: c.trackingIds ?? '' };
  }

  cancelEdit(): void { this.editingId = null; }

  saveEdit(c: Commitment): void {
    this.commitmentService.update(c.id, this.editForm).subscribe(() => {
      this.editingId = null;
      this.load();
    });
  }
}
