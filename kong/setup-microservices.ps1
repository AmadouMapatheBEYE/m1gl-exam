$KONG = "http://localhost:8001"

Write-Host ""
Write-Host "=== Configuration Kong - 3 Microservices ===" -ForegroundColor Cyan
Write-Host ""

# Attente Kong
$ready = $false
for ($i = 0; $i -lt 10; $i++) {
    try {
        Invoke-RestMethod -Uri "$KONG/status" -Method GET -ErrorAction Stop | Out-Null
        $ready = $true; break
    } catch { Start-Sleep -Seconds 2 }
}
if (-not $ready) { Write-Host "ERREUR: Kong non disponible" -ForegroundColor Red; exit 1 }

# Fonction helper
function Add-Service($name, $url) {
    try {
        Invoke-RestMethod -Uri "$KONG/services" -Method POST -Body @{ name=$name; url=$url } -ErrorAction Stop | Out-Null
        Write-Host "  [OK] Service $name -> $url" -ForegroundColor Green
    } catch { Write-Host "  [INFO] Service $name deja existant" -ForegroundColor Gray }
}

function Add-Route($name, $svc, $path) {
    try {
        $body = "{`"name`":`"$name`",`"paths`":[`"$path`"],`"strip_path`":false,`"service`":{`"name`":`"$svc`"}}"
        Invoke-RestMethod -Uri "$KONG/routes" -Method POST -ContentType "application/json" -Body $body -ErrorAction Stop | Out-Null
        Write-Host "  [OK] Route $path -> $svc" -ForegroundColor Green
    } catch { Write-Host "  [INFO] Route $name deja existante" -ForegroundColor Gray }
}

function Add-RateLimit($svc) {
    try {
        Invoke-RestMethod -Uri "$KONG/services/$svc/plugins" -Method POST -Body @{
            name = "rate-limiting"
            "config.minute" = 200
            "config.policy" = "local"
        } -ErrorAction Stop | Out-Null
        Write-Host "  [OK] Rate limiting active sur $svc" -ForegroundColor Green
    } catch { Write-Host "  [INFO] Rate limiting deja configure sur $svc" -ForegroundColor Gray }
}

# ── ServiceRH :5168 ───────────────────────────────────────────────────────────
Write-Host "[1] ServiceRH (port 5168)" -ForegroundColor Yellow
Add-Service "service-rh"  "http://host.docker.internal:5168"
Add-Route   "rh-route"    "service-rh"  "/rh"
Add-RateLimit "service-rh"

# ── ServiceERP :5169 ──────────────────────────────────────────────────────────
Write-Host "[2] ServiceERP (port 5169)" -ForegroundColor Yellow
Add-Service "service-erp" "http://host.docker.internal:5169"
Add-Route   "erp-route"   "service-erp" "/erp"
Add-RateLimit "service-erp"

# ── ServiceCRM :5170 ──────────────────────────────────────────────────────────
Write-Host "[3] ServiceCRM (port 5170)" -ForegroundColor Yellow
Add-Service "service-crm" "http://host.docker.internal:5170"
Add-Route   "crm-route"   "service-crm" "/crm"
Add-RateLimit "service-crm"

# ── Resume ────────────────────────────────────────────────────────────────────
Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "Microservices configures dans Kong !" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Routes disponibles via Kong (:8000) :" -ForegroundColor Yellow
Write-Host "  http://localhost:8000/rh/employes"
Write-Host "  http://localhost:8000/rh/employes/stats"
Write-Host "  http://localhost:8000/erp/produits"
Write-Host "  http://localhost:8000/erp/produits/stats"
Write-Host "  http://localhost:8000/crm/clients"
Write-Host "  http://localhost:8000/crm/clients/stats"
Write-Host ""
