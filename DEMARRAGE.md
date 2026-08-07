# Guide de démarrage — M1GL

---

## Prérequis

- **Docker Desktop** — en cours d'exécution
- **.NET 10 SDK** — `dotnet --version`
- **Node.js 20+** — `node --version`
- **Angular CLI 22+** — `ng version`

---

## Mode 1 — SSO uniquement (rapide)

Minimum pour tester le Single Sign-On entre les 4 apps.

**Terminal 0 — Infrastructure :**
```bash
cd c:\Users\beyea\source\repos\M1GL
docker-compose up -d postgres keycloak
```

Attendre ~20 secondes que Keycloak démarre.

**Terminal 1 :**
```bash
cd c:\Users\beyea\source\repos\M1GL\PortailSSO
npm start
```

**Terminal 2 :**
```bash
cd c:\Users\beyea\source\repos\M1GL\AppRH
npm start
```

**Terminal 3 :**
```bash
cd c:\Users\beyea\source\repos\M1GL\AppERP
npm start
```

**Terminal 4 :**
```bash
cd c:\Users\beyea\source\repos\M1GL\AppCRM
npm start
```

**Test SSO :**
1. http://localhost:4200 → login `alice` / `Test1234!`
2. http://localhost:4201 → connecté automatiquement ✅
3. http://localhost:4202 → connecté automatiquement ✅
4. http://localhost:4203 → connecté automatiquement ✅
5. Déconnexion → déconnecté de toutes les apps ✅

---

## Mode 2 — Architecture complète

Toutes les fonctionnalités : données réelles, cache, logs, stockage.

### Étape 1 — Infrastructure Docker

```bash
cd c:\Users\beyea\source\repos\M1GL
docker-compose up -d
```

Vérifier que tout tourne :
```bash
docker-compose ps
```

> Elasticsearch prend ~60 secondes à démarrer.

### Étape 2 — Configurer Kong

Attendre ~30 secondes après le démarrage de Kong :

```bash
cd c:\Users\beyea\source\repos\M1GL\kong
.\setup-kong.ps1
.\setup-microservices.ps1
```

### Étape 3 — Backend principal

```bash
cd c:\Users\beyea\source\repos\M1GL\backendM1GL
dotnet run
```
→ http://localhost:5167

### Étape 4 — 3 Microservices (3 terminaux)

**Terminal A — ServiceRH :**
```bash
cd c:\Users\beyea\source\repos\M1GL\ServiceRH
dotnet run
```
→ http://localhost:5168

**Terminal B — ServiceERP :**
```bash
cd c:\Users\beyea\source\repos\M1GL\ServiceERP
dotnet run
```
→ http://localhost:5169

**Terminal C — ServiceCRM :**
```bash
cd c:\Users\beyea\source\repos\M1GL\ServiceCRM
dotnet run
```
→ http://localhost:5170

### Étape 5 — Applications Angular (4 terminaux)

**Terminal 1 — Portail SSO :**
```bash
cd c:\Users\beyea\source\repos\M1GL\PortailSSO
npm start
```

**Terminal 2 — App RH :**
```bash
cd c:\Users\beyea\source\repos\M1GL\AppRH
npm start
```

**Terminal 3 — App ERP :**
```bash
cd c:\Users\beyea\source\repos\M1GL\AppERP
npm start
```

**Terminal 4 — App CRM :**
```bash
cd c:\Users\beyea\source\repos\M1GL\AppCRM
npm start
```

### Étape 6 — Initialiser MinIO (une seule fois)

```
http://localhost:5167/api/storage/buckets/init
```

---

## Résumé des terminaux

| # | Commande | Port |
|---|----------|------|
| 0 | `docker-compose up -d` | Infrastructure |
| 0 | `.\setup-kong.ps1` + `.\setup-microservices.ps1` | Kong |
| 1 | `cd backendM1GL && dotnet run` | :5167 |
| 2 | `cd ServiceRH && dotnet run` | :5168 |
| 3 | `cd ServiceERP && dotnet run` | :5169 |
| 4 | `cd ServiceCRM && dotnet run` | :5170 |
| 5 | `cd PortailSSO && npm start` | :4200 |
| 6 | `cd AppRH && npm start` | :4201 |
| 7 | `cd AppERP && npm start` | :4202 |
| 8 | `cd AppCRM && npm start` | :4203 |

---

## Quand ai-je besoin des microservices ?

| Fonctionnalité | ServiceRH | ServiceERP | ServiceCRM | backendM1GL |
|----------------|-----------|-----------|------------|------------|
| SSO entre les apps | ❌ | ❌ | ❌ | ❌ |
| Données employés réelles | ✅ | ❌ | ❌ | ❌ |
| Données produits réelles | ❌ | ✅ | ❌ | ❌ |
| Données clients réelles | ❌ | ❌ | ✅ | ❌ |
| Cache Redis demo | ❌ | ❌ | ❌ | ✅ |
| Logs ELK | ❌ | ❌ | ❌ | ✅ |
| Upload MinIO | ❌ | ❌ | ❌ | ✅ |
| Stats PostgreSQL | ❌ | ❌ | ❌ | ✅ |

> Si un microservice ne tourne pas, l'app Angular affiche un message d'erreur
> et propose la commande pour le démarrer.

---

## URLs de vérification

### Applications
```
http://localhost:4200   Portail SSO
http://localhost:4201   App RH        (données depuis ServiceRH)
http://localhost:4202   App ERP       (données depuis ServiceERP)
http://localhost:4203   App CRM       (données depuis ServiceCRM)
```

### Microservices (direct)
```
http://localhost:5168/rh/employes/stats
http://localhost:5169/erp/produits/stats
http://localhost:5170/crm/clients/stats
```

### Via Kong Gateway
```
http://localhost:8000/rh/employes/stats
http://localhost:8000/erp/produits/stats
http://localhost:8000/crm/clients/stats
http://localhost:8000/api/cache/demo
http://localhost:8000/api/database/health
```

### Administration
```
http://localhost:8080   Keycloak Admin    (admin / admin)
http://localhost:8001   Kong Admin API
http://localhost:1337   Konga UI          (admin / admin123)
http://localhost:8081   Redis Commander   (admin / admin)
http://localhost:5601   Kibana
http://localhost:9001   MinIO Console     (minioadmin / minioadmin123)
http://localhost:5050   pgAdmin           (admin@gmail.com / admin123)
```

---

## Commandes Docker utiles

```bash
# Voir tous les conteneurs
docker-compose ps

# Logs d'un conteneur
docker logs m1gl-keycloak
docker logs m1gl-kong
docker logs m1gl-elasticsearch
docker logs m1gl-postgres-app

# Arrêter tout
docker-compose down

# Arrêter et supprimer les volumes (reset complet)
docker-compose down -v

# Redémarrer un seul conteneur
docker-compose restart keycloak
docker-compose restart kong
```

---

## Mots de passe

| Service | Login |
|---------|-------|
| alice (SSO) | `Test1234!` |
| admin (SSO) | `Test1234!` |
| Keycloak Admin | `admin` / `admin` |
| Konga | `admin` / `admin123` |
| Redis Commander | `admin` / `admin` |
| MinIO Console | `minioadmin` / `minioadmin123` |
| pgAdmin | `admin@gmail.com` / `admin123` |
| PostgreSQL App | `m1gl` / `m1gl123` (port 5433) |
| PostgreSQL DW | `m1gl_dw` / `m1gl_dw123` (port 5434) |

---

## Dépannage

**Keycloak — "Local access required" :**
```bash
docker-compose down
docker-compose up -d
```

**Kong — routes manquantes :**
```bash
cd kong
.\setup-kong.ps1
.\setup-microservices.ps1
```

**Angular — page blanche :**
- Vérifier que Keycloak tourne sur :8080
- Ouvrir F12 → Console pour voir l'erreur

**App RH/ERP/CRM — "Service indisponible" :**
- Le microservice correspondant n'est pas démarré
- Lancer `dotnet run` dans le dossier du service
- Vérifier que le service écoute sur le bon port (5168/5169/5170)

**App RH/ERP/CRM — données ne s'affichent pas malgré le service démarré :**
- Vérifier dans F12 → Console la vraie erreur
- Si erreur CORS : le service n'a pas redémarré après modification du code
- Si erreur 500 : vérifier les logs du service (colonne PostgreSQL manquante)
- Si erreur 401 : vérifier que `app.config.ts` utilise `provideHttpClient()` sans `includeBearerTokenInterceptor` pour les endpoints publics

**Elasticsearch — timeout au démarrage :**
- Attendre 60-90 secondes après `docker-compose up`
- Vérifier : http://localhost:9200

**PostgreSQL — connexion refusée :**
```bash
docker-compose up -d postgres-app
# Attendre le healthcheck (~10s)
```

**npm start — erreur zone.js :**
- Vérifier que `"polyfills": ["zone.js"]` est dans `angular.json`
- Relancer `npm start`
