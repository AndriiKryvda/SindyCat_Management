import { Component, OnInit, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/models';

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './order-form.html',
  styleUrl: './order-form.scss'
})
export class OrderFormComponent implements OnInit {
  isEdit = false;
  orderId: number | null = null;
  saving = signal(false);
  screenshotFile: File | null = null;
  hasScreenshot = false;
  screenshotPreviewUrl: string | null = null;

  form = {
    name: '',
    modelFileLink: '',
    description: '',
    totalItems: 1,
    etaDate: ''
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');
      if (idParam) {
        this.isEdit = true;
        this.orderId = +idParam;
        this.orderService.getById(this.orderId).subscribe({
          next: o => {
            this.form = {
              name: o.name,
              modelFileLink: o.modelFileLink ?? '',
              description: o.description ?? '',
              totalItems: o.totalItems,
              etaDate: o.etaDate ? o.etaDate.substring(0, 10) : ''
            };
            this.hasScreenshot = o.hasScreenshot;
            if (o.hasScreenshot) {
              this.screenshotPreviewUrl = this.orderService.getScreenshotUrl(this.orderId!);
            }
            this.cdr.markForCheck();
          },
          error: err => console.error('Failed to load order', err)
        });
      }
    });
  }

  onFileSelect(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.screenshotFile = input.files[0];
      // Generate local preview
      const reader = new FileReader();
      reader.onload = () => {
        this.screenshotPreviewUrl = reader.result as string;
        this.cdr.markForCheck();
      };
      reader.readAsDataURL(this.screenshotFile);
    }
  }

  submit(): void {
    this.saving.set(true);
    const payload = {
      name: this.form.name,
      modelFileLink: this.form.modelFileLink || undefined,
      description: this.form.description || undefined,
      totalItems: this.form.totalItems,
      etaDate: this.form.etaDate || undefined
    };

    const obs = this.isEdit
      ? this.orderService.update(this.orderId!, payload)
      : this.orderService.create(payload as any);

    obs.subscribe({
      next: (order: Order) => {
        const id = this.isEdit ? this.orderId! : order.id;
        if (this.screenshotFile) {
          this.orderService.uploadScreenshot(id, this.screenshotFile).subscribe(() => {
            this.saving.set(false);
            this.router.navigate(['/orders', id]);
          });
        } else {
          this.saving.set(false);
          this.router.navigate(['/orders', id]);
        }
      },
      error: () => this.saving.set(false)
    });
  }
}
