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

  error = signal('');

  crear(nom: string, pressupost: string, inici: string, fi: string) {
    this.error.set('');

    if (!inici || !fi) {
      this.error.set('Has d\'omplir les dues dates.');
      return;
    }

    this.http
      .post<Campanya>('http://localhost:5080/campaigns', {
        nom,
        pressupostTotal: Number(pressupost),
        dataInici: new Date(inici).toISOString(),
        dataFi: new Date(fi).toISOString(),
      })
      .subscribe({
        next: nova => this.campanyes.update(llista => [...llista, nova]),
        error: e => this.error.set(typeof e.error === 'string' ? e.error : 'No s\'ha pogut crear la campanya.'),
      });
  }

  canviarEstat(id: string, estat: string) {
    this.error.set('');
    this.http
      .patch<Campanya>(`http://localhost:5080/campaigns/${id}/status`, { estat })
      .subscribe(this.gestionarResposta);
  }

  consumir(id: string, valor: string) {
    this.error.set('');
    this.http
      .post<Campanya>(`http://localhost:5080/campaigns/${id}/consume`, { import: Number(valor) })
      .subscribe(this.gestionarResposta);
  }

  filtrar(estat: string) {
    this.error.set('');
    const url = 'http://localhost:5080/campaigns' + (estat ? `?estat=${estat}` : '');
    this.http.get<Campanya[]>(url).subscribe(dades => this.campanyes.set(dades));
  }

  private gestionarResposta = {
    next: (actualitzada: Campanya) =>
      this.campanyes.update(llista => llista.map(c => (c.id === actualitzada.id ? actualitzada : c))),
    error: (e: any) =>
      this.error.set(typeof e.error === 'string' ? e.error : 'No s\'ha pogut fer l\'operació.'),
  };
}