# M1GL — Architecture Microservices

Stack complète : **Keycloak · Redis · ELK · Kong · MinIO · PostgreSQL · 3 Microservices · 4 Apps Angular**

---

## Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        ZONE ONI                                  │
│                                                                  │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐        │
│  │PortailSSO│  │  AppRH   │  │  AppERP  │  │  AppCRM  │  FRONT │
│  │  :4200   │  │  :4201   │  │  :4202   │  │  :4203   │        │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘        │
│       └─────────────┴─────────────┴──────────────┘              │
│                              │                                   │
│                   ┌──────────▼──────────┐                        │
│                   │   Kong API Gateway   │  :8000                │
│                   └──┬──────┬──────┬────┘                        │
│                      │      │      │                             │
│           /rh/*       │ /erp/*│ /crm/*│                          │
│       ┌───▼──────┐ ┌──▼──────┐ ┌─▼───────┐                     │
│       │ServiceRH │ │ServiceERP│ │ServiceCRM│  MICROSERVICES      │
│       │  :5168   │ │  :5169   │ │  :5170   │                    │
│       └──────────┘ └──────────┘ └──────────┘                    │
│                                                                  │
│  backendM1GL :5167  (Cache, Logs, Storage, Auth)                │
│                                                                  │
│  ┌─────────┐  ┌──────────┐  ┌──────────────────────┐           │
│  │  Redis  │  │ Keycloak │  │    Serilog + ELK      │  INFRA   │
│  │  :6379  │  │  :8080   │  │   :9200 / :5601       │          │
│  └─────────┘  └──────────┘  └──────────────────────┘           │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                   ZONE STOCKAGE (RTO/RPO)                        │
│                                                                  │
│  ┌──────────────────┐  ┌──────────────────┐  ┌──────────────┐  │
│  │  PostgreSQL App  │  │  PostgreSQL DW   │  │    MinIO     │  │
│  │     :5433        │  │     :5434        │  │  :9000/9001  │  │
│  │ rh/erp/crm/audit │  │  Star Schema     │  │  S3-compat.  │  │
│  └──────────────────┘  └──────────────────┘  └──────────────┘  │
└─────────────────────────────────────────────────────────────────┘
```

---

## Stack technique

| Composant | Technologie | Version | Port |
|-----------|-------------|---------|------|
| IAM / SSO | Keycloak | 24.0 | 8080 |
| API Gateway | Kong | 3.7 | 8000 / 8001 |
| Cache | Redis | 7-alpine | 6379 |
| Logs | Elasticsearch + Kibana | 8.13 | 9200 / 5601 |
| Object Storage | MinIO | latest | 9000 / 9001 |
| Base de données App | PostgreSQL | 16 | 5433 |
| DataWarehouse | PostgreSQL (Star Schema) | 16 | 5434 |
| Backend principal | ASP.NET Core | net10 | 5167 |
| Microservice RH | ASP.NET Core | net10 | 5168 |
| Microservice ERP | ASP.NET Core | net10 | 5169 |
| Microservice CRM | ASP.NET Core | net10 | 5170 |
| Portail SSO | Angular + keycloak-angular | 22 | 4200 |
| Application RH | Angular + keycloak-angular | 22 | 4201 |
| Application ERP | Angular + keycloak-angular | 22 | 4202 |
| Application CRM | Angular + keycloak-angular | 22 | 4203 |

---

## Démarrage rapide

Voir **[DEMARRAGE.md](./DEMARRAGE.md)** pour le guide complet avec toutes les commandes.

### Mode SSO uniquement (minimal)

```bash
# Infrastructure
docker-compose up -d postgres keycloak

# 4 apps Angular (4 terminaux)
cd PortailSSO && npm start
cd AppRH      && npm start
cd AppERP     && npm start
cd AppCRM     && npm start
```

### Mode complet (toutes fonctionnalités)

```bash
# Infrastructure complète
docker-compose up -d

# Kong
cd kong && .\setup-kong.ps1 && .\setup-microservices.ps1

# Backend + microservices (4 terminaux)
cd backendM1GL && dotnet run
cd ServiceRH   && dotnet run
cd ServiceERP  && dotnet run
cd ServiceCRM  && dotnet run

# Apps Angular (4 terminaux)
cd PortailSSO && npm start
cd AppRH      && npm start
cd AppERP     && npm start
cd AppCRM     && npm start
```

---

## Utilisateurs

| Username | Password | Rôles |
|----------|----------|-------|
| `alice` | `Test1234!` | user, rh, erp, crm |
| `admin` | `Test1234!` | user, admin, rh, erp, crm |

---

## URLs de l'application

| Service | URL | Login |
|---------|-----|-------|
| Portail SSO | http://localhost:4200 | alice / Test1234! |
| Application RH | http://localhost:4201 | SSO automatique |
| Application ERP | http://localhost:4202 | SSO automatique |
| Application CRM | http://localhost:4203 | SSO automatique |

---

## URLs d'administration

| Service | URL | Login |
|---------|-----|-------|
| Keycloak Admin | http://localhost:8080 | admin / admin |
| Kong Admin API | http://localhost:8001 | — |
| Konga UI | http://localhost:1337 | admin / admin123 |
| Redis Commander | http://localhost:8081 | admin / admin |
| Kibana | http://localhost:5601 | — |
| MinIO Console | http://localhost:9001 | minioadmin / minioadmin123 |
| pgAdmin | http://localhost:5050 | admin@gmail.com / admin123 |

---

## Endpoints API via Kong (:8000)

### ServiceRH
| Méthode | Route | Auth | Description |
|---------|-------|------|-------------|
| GET | `/rh/employes` | Public | Liste des employés |
| GET | `/rh/employes/{id}` | Public | Détail employé |
| POST | `/rh/employes` | JWT | Créer un employé |
| PUT | `/rh/employes/{id}` | JWT | Modifier un employé |
| DELETE | `/rh/employes/{id}` | JWT | Supprimer un employé |
| GET | `/rh/employes/stats` | Public | Statistiques RH |

### ServiceERP
| Méthode | Route | Auth | Description |
|---------|-------|------|-------------|
| GET | `/erp/produits` | Public | Liste des produits |
| GET | `/erp/produits/{id}` | Public | Détail produit |
| POST | `/erp/produits` | JWT | Créer un produit |
| GET | `/erp/produits/stats` | Public | Statistiques ERP |
| GET | `/erp/commandes` | Public | Liste des commandes |
| POST | `/erp/commandes` | JWT | Créer une commande |

### ServiceCRM
| Méthode | Route | Auth | Description |
|---------|-------|------|-------------|
| GET | `/crm/clients` | Public | Liste des clients |
| GET | `/crm/clients/{id}` | Public | Détail client |
| POST | `/crm/clients` | JWT | Créer un client |
| PUT | `/crm/clients/{id}` | JWT | Modifier un client |
| GET | `/crm/clients/stats` | Public | Statistiques CRM |
| GET | `/crm/interactions/{clientId}` | Public | Interactions client |

### Backend principal (:5167)
| Route | Auth | Description |
|-------|------|-------------|
| `GET /api/cache/demo` | Public | Démo Redis cache |
| `GET /api/cache/stats` | Public | Stats Redis |
| `GET /api/storage/info` | Public | Info MinIO |
| `GET /api/storage/buckets/init` | Public | Init bucket |
| `GET /api/logs/test` | Public | Test logs ELK |
| `GET /api/database/health` | Public | Santé PostgreSQL |
| `GET /api/database/stats` | Public | Stats DB |
| `GET /api/user/me` | JWT | Profil utilisateur |
| `GET /api/gateway/info` | Public | Headers Kong |

---

## Structure du projet

```
M1GL/
├── docker-compose.yml          Infrastructure Docker
├── README.md                   Ce fichier
├── DEMARRAGE.md                Guide de démarrage complet
│
├── keycloak/
│   └── realm-export.json       Realm M1GL (import automatique)
│
├── kong/
│   ├── setup-kong.ps1          Config Kong (backend principal)
│   └── setup-microservices.ps1 Config Kong (3 microservices)
│
├── database/
│   ├── init-app.sql            Schéma PostgreSQL App (rh/erp/crm/audit)
│   ├── init-dw.sql             Schéma DataWarehouse (star schema)
│   └── pgadmin-servers.json    Config pgAdmin
│
├── backendM1GL/                Backend principal ASP.NET Core (:5167)
├── ServiceRH/                  Microservice RH (:5168)
├── ServiceERP/                 Microservice ERP (:5169)
├── ServiceCRM/                 Microservice CRM (:5170)
│
├── PortailSSO/                 Angular app SSO (:4200)
├── AppRH/                      Angular app RH (:4201) → ServiceRH
├── AppERP/                     Angular app ERP (:4202) → ServiceERP
└── AppCRM/                     Angular app CRM (:4203) → ServiceCRM
```
