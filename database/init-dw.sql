-- ─────────────────────────────────────────────────────────────────────────────
-- DataWarehouse M1GL — Schéma analytique (Star Schema)
-- PostgreSQL 16
-- ─────────────────────────────────────────────────────────────────────────────

CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ─────────────────────────────────────────────────────────────────────────────
-- DIMENSIONS
-- ─────────────────────────────────────────────────────────────────────────────

-- Dimension Temps
CREATE TABLE dim_temps (
    id          SERIAL PRIMARY KEY,
    date_val    DATE UNIQUE NOT NULL,
    jour        INTEGER,
    mois        INTEGER,
    trimestre   INTEGER,
    annee       INTEGER,
    nom_jour    VARCHAR(20),
    nom_mois    VARCHAR(20),
    est_weekend BOOLEAN
);

-- Dimension Produit
CREATE TABLE dim_produit (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    reference   VARCHAR(50),
    nom         VARCHAR(200),
    categorie   VARCHAR(100),
    prix_ht     DECIMAL(10,2)
);

-- Dimension Client
CREATE TABLE dim_client (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    nom         VARCHAR(200),
    ville       VARCHAR(100),
    pays        VARCHAR(100),
    type_client VARCHAR(30)
);

-- Dimension Employe
CREATE TABLE dim_employe (
    id          UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    nom_complet VARCHAR(200),
    departement VARCHAR(100),
    poste       VARCHAR(100)
);

-- ─────────────────────────────────────────────────────────────────────────────
-- TABLES DE FAITS
-- ─────────────────────────────────────────────────────────────────────────────

-- Fait Ventes
CREATE TABLE fait_ventes (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    date_id         INTEGER REFERENCES dim_temps(id),
    produit_id      UUID REFERENCES dim_produit(id),
    client_id       UUID REFERENCES dim_client(id),
    employe_id      UUID REFERENCES dim_employe(id),
    quantite        INTEGER NOT NULL,
    montant_ht      DECIMAL(12,2),
    montant_ttc     DECIMAL(12,2),
    marge           DECIMAL(12,2),
    created_at      TIMESTAMPTZ DEFAULT NOW()
);

-- Fait Activite RH
CREATE TABLE fait_activite_rh (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    date_id         INTEGER REFERENCES dim_temps(id),
    employe_id      UUID REFERENCES dim_employe(id),
    heures_travail  DECIMAL(5,2),
    absences        INTEGER DEFAULT 0,
    performance     DECIMAL(3,2),
    created_at      TIMESTAMPTZ DEFAULT NOW()
);

-- ─────────────────────────────────────────────────────────────────────────────
-- VUES ANALYTIQUES
-- ─────────────────────────────────────────────────────────────────────────────

-- Vue : CA par mois
CREATE OR REPLACE VIEW v_ca_par_mois AS
SELECT
    t.annee,
    t.mois,
    t.nom_mois,
    COUNT(fv.id)        AS nb_commandes,
    SUM(fv.montant_ht)  AS ca_ht,
    SUM(fv.montant_ttc) AS ca_ttc,
    SUM(fv.marge)       AS marge_totale
FROM fait_ventes fv
JOIN dim_temps t ON fv.date_id = t.id
GROUP BY t.annee, t.mois, t.nom_mois
ORDER BY t.annee DESC, t.mois DESC;

-- Vue : Top produits
CREATE OR REPLACE VIEW v_top_produits AS
SELECT
    p.reference,
    p.nom,
    p.categorie,
    SUM(fv.quantite)    AS qte_vendue,
    SUM(fv.montant_ht)  AS ca_ht,
    SUM(fv.marge)       AS marge_totale
FROM fait_ventes fv
JOIN dim_produit p ON fv.produit_id = p.id
GROUP BY p.reference, p.nom, p.categorie
ORDER BY ca_ht DESC;

-- Vue : Performance commerciaux
CREATE OR REPLACE VIEW v_performance_commerciaux AS
SELECT
    e.nom_complet,
    e.departement,
    COUNT(fv.id)        AS nb_ventes,
    SUM(fv.montant_ht)  AS ca_total,
    AVG(fv.montant_ht)  AS panier_moyen
FROM fait_ventes fv
JOIN dim_employe e ON fv.employe_id = e.id
GROUP BY e.nom_complet, e.departement
ORDER BY ca_total DESC;

-- ─────────────────────────────────────────────────────────────────────────────
-- DONNÉES DE TEST (Dimension Temps — 2024-2026)
-- ─────────────────────────────────────────────────────────────────────────────

INSERT INTO dim_temps (date_val, jour, mois, trimestre, annee, nom_jour, nom_mois, est_weekend)
SELECT
    d::DATE,
    EXTRACT(DAY FROM d)::INTEGER,
    EXTRACT(MONTH FROM d)::INTEGER,
    EXTRACT(QUARTER FROM d)::INTEGER,
    EXTRACT(YEAR FROM d)::INTEGER,
    TO_CHAR(d, 'Day'),
    TO_CHAR(d, 'Month'),
    EXTRACT(DOW FROM d) IN (0, 6)
FROM generate_series('2024-01-01'::DATE, '2026-12-31'::DATE, '1 day') AS d;

INSERT INTO dim_produit (reference, nom, categorie, prix_ht) VALUES
    ('PROD-001', 'Licence ERP Standard',   'Logiciel',  1200.00),
    ('PROD-002', 'Module CRM Pro',          'Logiciel',   800.00),
    ('PROD-003', 'Formation Angular 3j',    'Formation', 2400.00),
    ('PROD-004', 'Support Premium Annuel',  'Service',   3600.00);

INSERT INTO dim_client (nom, ville, pays, type_client) VALUES
    ('Entreprise Dupont SA', 'Montreal', 'Canada', 'client'),
    ('Tech Solutions SARL',  'Quebec',   'Canada', 'prospect'),
    ('Groupe Martin',        'Laval',    'Canada', 'vip'),
    ('Innovatech SAS',       'Montreal', 'Canada', 'client');

INSERT INTO dim_employe (nom_complet, departement, poste) VALUES
    ('Alice Dupont',   'Informatique', 'Dev Senior'),
    ('Bob Martin',     'Finance',      'Comptable'),
    ('Carole Leroy',   'Marketing',    'Chef de projet'),
    ('David Bernard',  'RH',           'DRH');
