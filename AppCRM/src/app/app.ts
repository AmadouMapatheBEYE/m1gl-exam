import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import Keycloak from 'keycloak-js';

interface Client {
  id:              string;
  nom:             string;
  email:           string | null;
  telephone:       string | null;
  ville:           string | null;
  typeClient:      string;
  chiffreAffaires: number;
}

interface CrmStats {
  service:         string;
  totalClients:    number;
  chiffreAffaires: number;
  parType:         { type: string; count: number }[];
  interactions:    number;
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.html',
  styleUrls: ['./app.scss'],
})
export class App implements OnInit {
  private readonly keycloak = inject(Keycloak);
  private readonly http     = inject(HttpClient);

  firstName = '';
  lastName  = '';
  email     = '';

  clients = signal<Client[]>([]);
  stats   = signal<CrmStats | null>(null);
  loading = signal(true);
  error   = signal<string | null>(null);

  private readonly API = 'http://localhost:5170/crm';

  async ngOnInit() {
    try {
      await this.keycloak.loadUserProfile();
      this.firstName = this.keycloak.profile?.firstName ?? '';
      this.lastName  = this.keycloak.profile?.lastName  ?? '';
      this.email     = this.keycloak.profile?.email     ?? '';
    } catch (e) {
      console.error('Erreur profil Keycloak', e);
    }
    this.chargerDonnees();
  }

  chargerDonnees() {
    this.loading.set(true);
    this.error.set(null);

    this.http.get<CrmStats>(`${this.API}/clients/stats`).subscribe({
      next:  s => this.stats.set(s),
      error: e => console.error('Stats CRM indisponibles', e)
    });

    this.http.get<Client[]>(`${this.API}/clients`).subscribe({
      next:  data => { this.clients.set(data); this.loading.set(false); },
      error: err  => {
        this.error.set('ServiceCRM indisponible — démarrer : cd ServiceCRM && dotnet run');
        this.loading.set(false);
      }
    });
  }

  logout() {
    this.keycloak.logout({ redirectUri: 'http://localhost:4200' });
  }
}
