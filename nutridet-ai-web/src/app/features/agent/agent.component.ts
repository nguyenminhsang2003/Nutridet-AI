import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { NutriDetApiService } from '../../core/services/nutridet-api.service';

interface ChatMessage {
  role: 'user' | 'assistant';
  text: string;
}

@Component({
  selector: 'app-agent',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './agent.component.html',
  styleUrl: './agent.component.css'
})
export class AgentComponent {
  private readonly api = inject(NutriDetApiService);

  messages: ChatMessage[] = [];
  input = '';
  loading = false;
  error = '';

  readonly suggestions = [
    'Hôm nay tôi ăn thế nào?',
    'Món nào làm điểm cao nhất hôm nay?',
    'Công thức tính điểm hiện tại là gì?'
  ];

  ask(message?: string): void {
    const text = (message ?? this.input).trim();
    if (!text || this.loading) {
      return;
    }

    this.error = '';
    this.messages.push({ role: 'user', text });
    this.input = '';
    this.loading = true;

    this.api.askAgent(text).subscribe({
      next: (res) => {
        this.messages.push({ role: 'assistant', text: res.reply });
        this.loading = false;
      },
      error: () => {
        this.error = 'Trợ lý đang bận hoặc gặp lỗi. Bạn thử lại sau nhé.';
        this.loading = false;
      }
    });
  }
}
