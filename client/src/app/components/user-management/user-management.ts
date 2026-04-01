import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserService } from '../../services/user.service';
import { User } from '../../models/models';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-management.html',
  styleUrl: './user-management.scss'
})
export class UserManagementComponent implements OnInit {
  users = signal<User[]>([]);
  loading = signal(true);
  showForm = false;
  editingUser: User | null = null;

  form = { email: '', nickname: '', password: '', role: 'User' };

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.userService.getAll().subscribe({
      next: data => { this.users.set(data); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  openCreate(): void {
    this.editingUser = null;
    this.form = { email: '', nickname: '', password: '', role: 'User' };
    this.showForm = true;
  }

  openEdit(u: User): void {
    this.editingUser = u;
    this.form = { email: u.email, nickname: u.nickname, password: '', role: u.role };
    this.showForm = true;
  }

  cancel(): void {
    this.showForm = false;
  }

  save(): void {
    if (this.editingUser) {
      const data: any = { nickname: this.form.nickname, role: this.form.role };
      if (this.form.password) data.password = this.form.password;
      this.userService.update(this.editingUser.id, data).subscribe(() => {
        this.showForm = false;
        this.load();
      });
    } else {
      this.userService.create(this.form).subscribe(() => {
        this.showForm = false;
        this.load();
      });
    }
  }

  toggleActive(u: User): void {
    this.userService.update(u.id, { isActive: !u.isActive }).subscribe(() => this.load());
  }
}
