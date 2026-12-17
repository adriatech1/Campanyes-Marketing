import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';

interface Campanya {
  id: string;
  nom: string;
  pressupostTotal: number;
  pressupostConsumit: number;
  estat: string;
}

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
  private http = inject(HttpClient);
  campanyes = signal<Campanya[]>([]);

  constructor() {
    this.http
      .get<Campanya[]>('http://localhost:5080/campaigns')
      .subscribe(dades => this.campanyes.set(dades));
  }
}