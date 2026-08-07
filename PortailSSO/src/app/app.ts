import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import Keycloak from 'keycloak-js';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './app.html',
  styleUrls: ['./app.scss'],
})
export class App implements OnInit {
  private readonly keycloak = inject(Keycloak);

  title = 'Portail SSO – M1GL';
  firstName = '';
  lastName = '';
  email = '';
  roles: string[] = [];

  readonly apps = [
    {
      name: 'Application RH',
      url: 'http://localhost:4201',
      icon: '👥',
      color: '#4CAF50',
    },
    {
      name: 'Application ERP',
      url: 'http://localhost:4202',
      icon: '⚙️',
      color: '#2196F3',
    },
    {
      name: 'Application CRM',
      url: 'http://localhost:4203',
      icon: '🤝',
      color: '#FF9800',
    },
  ];

  async ngOnInit() {
    try {
      await this.keycloak.loadUserProfile();
      this.firstName = this.keycloak.profile?.firstName ?? '';
      this.lastName  = this.keycloak.profile?.lastName  ?? '';
      this.email     = this.keycloak.profile?.email     ?? '';
      this.roles     = this.keycloak.realmAccess?.roles ?? [];
    } catch (e) {
      console.error('Erreur chargement profil', e);
    }
  }

  logout() {
    this.keycloak.logout({ redirectUri: 'http://localhost:4200' });
  }

  get initials(): string {
    return `${this.firstName.charAt(0)}${this.lastName.charAt(0)}`.toUpperCase();
  }
}
