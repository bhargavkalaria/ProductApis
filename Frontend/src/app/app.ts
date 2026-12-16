import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterOutlet } from '@angular/router';
import { ProductViewModel } from './productviewmodel';

@Component({
  selector: 'app-root',
  imports: [CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected readonly title = signal('product-ui');
  isHomeLoaded = true;
  httpClient = inject(HttpClient);
  products = toSignal(this.httpClient.get<ProductViewModel[]>('https://localhost:44333/api/Products/GetProducts'), { initialValue: [] });

  ngOnInit(): void {
    this.httpClient.get('https://localhost:44333/api/Products/GetProducts').subscribe(res => {
      console.log(res);
    })
  }
}
