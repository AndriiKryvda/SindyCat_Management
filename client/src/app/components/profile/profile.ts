import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.html',
  styleUrl: './profile.scss'
})
export class ProfileComponent {
  nickname = '';
  currentPassword = '';
  newPassword = '';
  confirmPassword = '';
  message = signal('');
  messageType = signal<'success' | 'error'>('success');

  constructor(public auth: AuthService) {
    this.nickname = auth.user()?.nickname ?? '';
  }

  saveNickname(): void {
    this.auth.updateProfile(this.nickname).subscribe({
      next: () => this.showMsg('Nickname updated.', 'success'),
      error: () => this.showMsg('Failed to update nickname.', 'error')
    });
  }

  changePassword(): void {
    if (this.newPassword !== this.confirmPassword) {
      this.showMsg('Passwords do not match.', 'error');
      return;
    }
    this.auth.changePassword(this.currentPassword, this.newPassword).subscribe({
      next: () => {
        this.currentPassword = '';
        this.newPassword = '';
        this.confirmPassword = '';
        this.showMsg('Password changed.', 'success');
      },
      error: () => this.showMsg('Failed to change password. Check your current password.', 'error')
    });
  }

  private showMsg(text: string, type: 'success' | 'error'): void {
    this.message.set(text);
    this.messageType.set(type);
    setTimeout(() => this.message.set(''), 4000);
  }
}
