import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import Keycloak from 'keycloak-js';

interface Employe {
  id:          string;
  nom:         string;
  prenom:      string;
  email:       string;
  departement: string | null;
  poste:       string | null;
  statut:      string;
  salaire:     number | null;
}

interface RhStats {
  service: string;
  total:   number;
  actifs:  number;
  parDept: { dept: string; count: number }[];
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

  // Profil utilisateur
  firstName = '';
  lastName  = '';
  email     = '';

  // Données depuis ServiceRH via Kong
  employes  = signal<Employe[]>([]);
  stats     = signal<RhStats | null>(null);
  loading   = signal(true);
  error     = signal<string | null>(null);

  // URL directe vers ServiceRH (pas via Kong pour éviter les problèmes host.docker.internal)
  private readonly API = 'http://localhost:5168/rh';

  async ngOnInit() {
    // Profil Keycloak
    try {
      await this.keycloak.loadUserProfile();
      this.firstName = this.keycloak.profile?.firstName ?? '';
      this.lastName  = this.keycloak.profile?.lastName  ?? '';
      this.email     = this.keycloak.profile?.email     ?? '';
    } catch (e) {
      console.error('Erreur profil Keycloak', e);
    }

    // Données ServiceRH
    this.chargerDonnees();
  }

  chargerDonnees() {
    this.loading.set(true);
    this.error.set(null);

    // Stats
    this.http.get<RhStats>(`${this.API}/employes/stats`).subscribe({
      next:  s => this.stats.set(s),
      error: e => console.error('Stats RH indisponibles', e)
    });

    // Liste employés
    this.http.get<Employe[]>(`${this.API}/employes`).subscribe({
      next:  data => { this.employes.set(data); this.loading.set(false); },
      error: err  => {
        this.error.set('ServiceRH indisponible — démarrer : cd ServiceRH && dotnet run');
        this.loading.set(false);
      }
    });
  }

  logout() {
    this.keycloak.logout({ redirectUri: 'http://localhost:4200' });
  }
}
