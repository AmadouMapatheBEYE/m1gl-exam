import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import Keycloak from 'keycloak-js';

interface Produit {
  id:          string;
  reference:   string;
  nom:         string;
  prixHt:      number;
  stock:       number;
  stockMin:    number;
  categorie:   string | null;
  actif:       boolean;
}

interface ErpStats {
  service:        string;
  totalProduits:  number;
  totalCommandes: number;
  stockFaible:    number;
  parCategorie:   { cat: string; count: number }[];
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

  produits = signal<Produit[]>([]);
  stats    = signal<ErpStats | null>(null);
  loading  = signal(true);
  error    = signal<string | null>(null);

  private readonly API = 'http://localhost:5169/erp';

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

    this.http.get<ErpStats>(`${this.API}/produits/stats`).subscribe({
      next:  s => this.stats.set(s),
      error: e => console.error('Stats ERP indisponibles', e)
    });

    this.http.get<Produit[]>(`${this.API}/produits`).subscribe({
      next:  data => { this.produits.set(data); this.loading.set(false); },
      error: err  => {
        this.error.set('ServiceERP indisponible — démarrer : cd ServiceERP && dotnet run');
        this.loading.set(false);
      }
    });
  }

  logout() {
    this.keycloak.logout({ redirectUri: 'http://localhost:4200' });
  }

  stockFaible(p: Produit): boolean {
    return p.stock <= p.stockMin;
  }
}
