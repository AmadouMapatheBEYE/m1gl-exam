-- ─────────────────────────────────────────────────────────────────────────────
-- Base de données applicative M1GL
-- PostgreSQL 16 — Schéma principal
-- ─────────────────────────────────────────────────────────────────────────────

-- Extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pg_trgm";

-- ── Schémas ───────────────────────────────────────────────────────────────────
CREATE SCHEMA IF NOT EXISTS rh;
CREATE SCHEMA IF NOT EXISTS erp;
CREATE SCHEMA IF NOT EXISTS crm;
CREATE SCHEMA IF NOT EXISTS audit;

-- ─────────────────────────────────────────────────────────────────────────────
-- SCHÉMA RH
-- ─────────────────────────────────────────────────────────────────────────────

CREATE TABLE rh.employes (
    id            UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    keycloak_id   VARCHAR(255) UNIQUE,
    nom           VARCHAR(100) NOT NULL,
    prenom        VARCHAR(100) NOT NULL,
    email         VARCHAR(255) UNIQUE NOT NULL,
    departement   VARCHAR(100),
    poste         VARCHAR(100),
    date_embauche DATE,
    salaire       DECIMAL(10,2),
    statut        VARCHAR(20) DEFAULT 'actif' CHECK (statut IN ('actif', 'inactif', 'conge')),
    created_at    TIMESTAMPTZ DEFAULT NOW(),
    updated_at    TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE rh.departements (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    nom         VARCHAR(100) UNIQUE NOT NULL,
    responsable_id UUID REFERENCES rh.employes(id),
    budget      DECIMAL(12,2),
    created_at  TIMESTAMPTZ DEFAULT NOW()
);

-- ─────────────────────────────────────────────────────────────────────────────
-- SCHÉMA ERP
-- ─────────────────────────────────────────────────────────────────────────────

CREATE TABLE erp.produits (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    reference   VARCHAR(50) UNIQUE NOT NULL,
    nom         VARCHAR(200) NOT NULL,
    description TEXT,
    prix_ht     DECIMAL(10,2) NOT NULL,
    stock       INTEGER DEFAULT 0,
    stock_min   INTEGER DEFAULT 5,
    categorie   VARCHAR(100),
    actif       BOOLEAN DEFAULT TRUE,
    created_at  TIMESTAMPTZ DEFAULT NOW(),
    updated_at  TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE erp.commandes (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    numero          VARCHAR(50) UNIQUE NOT NULL,
    client_id       UUID,
    employe_id      UUID REFERENCES rh.employes(id),
    statut          VARCHAR(30) DEFAULT 'brouillon'
                    CHECK (statut IN ('brouillon','confirme','en_cours','livre','annule')),
    montant_ht      DECIMAL(12,2) DEFAULT 0,
    montant_tva     DECIMAL(12,2) DEFAULT 0,
    montant_ttc     DECIMAL(12,2) DEFAULT 0,
    date_commande   TIMESTAMPTZ DEFAULT NOW(),
    date_livraison  DATE,
    created_at      TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE erp.lignes_commande (
    id           UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    commande_id  UUID NOT NULL REFERENCES erp.commandes(id) ON DELETE CASCADE,
    produit_id   UUID NOT NULL REFERENCES erp.produits(id),
    quantite     INTEGER NOT NULL CHECK (quantite > 0),
    prix_unitaire DECIMAL(10,2) NOT NULL,
    montant_ht   DECIMAL(12,2) GENERATED ALWAYS AS (quantite * prix_unitaire) STORED
);

-- ─────────────────────────────────────────────────────────────────────────────
-- SCHÉMA CRM
-- ─────────────────────────────────────────────────────────────────────────────

CREATE TABLE crm.clients (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    nom             VARCHAR(200) NOT NULL,
    email           VARCHAR(255) UNIQUE,
    telephone       VARCHAR(20),
    adresse         TEXT,
    ville           VARCHAR(100),
    pays            VARCHAR(100) DEFAULT 'Canada',
    type_client     VARCHAR(30) DEFAULT 'prospect'
                    CHECK (type_client IN ('prospect','client','inactif','vip')),
    chiffre_affaires DECIMAL(12,2) DEFAULT 0,
    commercial_id   UUID REFERENCES rh.employes(id),
    created_at      TIMESTAMPTZ DEFAULT NOW(),
    updated_at      TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE crm.interactions (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    client_id   UUID NOT NULL REFERENCES crm.clients(id),
    employe_id  UUID REFERENCES rh.employes(id),
    type        VARCHAR(30) CHECK (type IN ('appel','email','reunion','demo','autre')),
    sujet       VARCHAR(255),
    notes       TEXT,
    date_interaction TIMESTAMPTZ DEFAULT NOW()
);

-- ─────────────────────────────────────────────────────────────────────────────
-- SCHÉMA AUDIT
-- ─────────────────────────────────────────────────────────────────────────────

CREATE TABLE audit.events (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    user_id     VARCHAR(255),
    username    VARCHAR(255),
    action      VARCHAR(100) NOT NULL,
    resource    VARCHAR(100),
    resource_id VARCHAR(255),
    details     JSONB,
    ip_address  INET,
    created_at  TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX idx_audit_user     ON audit.events(user_id);
CREATE INDEX idx_audit_action   ON audit.events(action);
CREATE INDEX idx_audit_created  ON audit.events(created_at DESC);
CREATE INDEX idx_audit_details  ON audit.events USING GIN(details);

-- ─────────────────────────────────────────────────────────────────────────────
-- DONNÉES DE TEST
-- ─────────────────────────────────────────────────────────────────────────────

INSERT INTO rh.employes (nom, prenom, email, departement, poste, date_embauche, salaire) VALUES
    ('Dupont',  'Alice',  'alice@m1gl.local',  'Informatique', 'Dev Senior',    '2022-01-15', 85000),
    ('Martin',  'Bob',    'bob@m1gl.local',    'Finance',      'Comptable',     '2021-06-01', 70000),
    ('Leroy',   'Carole', 'carole@m1gl.local', 'Marketing',    'Chef de projet','2023-03-10', 75000),
    ('Bernard', 'David',  'david@m1gl.local',  'RH',           'DRH',           '2020-09-01', 90000);

INSERT INTO erp.produits (reference, nom, prix_ht, stock, categorie) VALUES
    ('PROD-001', 'Licence ERP Standard',   1200.00, 50,  'Logiciel'),
    ('PROD-002', 'Module CRM Pro',          800.00, 30,  'Logiciel'),
    ('PROD-003', 'Formation Angular 3j',   2400.00, 20,  'Formation'),
    ('PROD-004', 'Support Premium Annuel', 3600.00, 100, 'Service');

INSERT INTO crm.clients (nom, email, telephone, ville, type_client, chiffre_affaires) VALUES
    ('Entreprise Dupont SA',  'contact@dupont.ca',   '514-555-0001', 'Montreal', 'client',   45000),
    ('Tech Solutions SARL',   'info@techsol.ca',     '438-555-0002', 'Quebec',   'prospect', 12500),
    ('Groupe Martin',         'admin@martin.ca',     '450-555-0003', 'Laval',    'vip',      89200),
    ('Innovatech SAS',        'hello@innovatech.ca', '514-555-0004', 'Montreal', 'client',   23000);

INSERT INTO audit.events (username, action, resource, details) VALUES
    ('system', 'APP_START',    'backend', '{"version":"1.0.0","env":"development"}'),
    ('alice',  'LOGIN',        'auth',    '{"realm":"M1GL","client":"portail-sso"}'),
    ('alice',  'VIEW_CLIENTS', 'crm',     '{"count":4}');
