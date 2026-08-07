# Configuration Kong API Gateway pour M1GL

$KONG_ADMIN = "http://localhost:8001"

Write-Host ""
Write-Host "=== Configuration Kong API Gateway M1GL ===" -ForegroundColor Cyan
Write-Host ""

# Attendre que Kong soit pret
Write-Host "Attente demarrage Kong..." -ForegroundColor Yellow
$maxRetries = 20
$retries = 0
do {
    Start-Sleep -Seconds 3
    $retries++
    try {
        $status = Invoke-RestMethod -Uri "$KONG_ADMIN/status" -Method GET -ErrorAction SilentlyContinue
        if ($status) { break }
    } catch { }
    Write-Host "  Tentative $retries/$maxRetries..." -ForegroundColor Gray
} while ($retries -lt $maxRetries)

if ($retries -ge $maxRetries) {
    Write-Host "ERREUR: Kong n'est pas disponible." -ForegroundColor Red
    exit 1
}
Write-Host "Kong est pret !" -ForegroundColor Green
Write-Host ""

# 1. Service : Backend M1GL
Write-Host "[1] Creation du service backend-m1gl..." -ForegroundColor Cyan
try {
    Invoke-RestMethod -Uri "$KONG_ADMIN/services" -Method POST -Body @{
        name     = "backend-m1gl"
        url      = "http://host.docker.internal:5167"
        protocol = "http"
    } -ErrorAction Stop | Out-Null
    Write-Host "    OK - Service backend-m1gl cree" -ForegroundColor Green
} catch {
    Write-Host "    INFO - Service deja existant" -ForegroundColor Gray
}

# 2. Route : /api
Write-Host "[2] Creation de la route /api..." -ForegroundColor Cyan
try {
    $routeBody = '{"name":"api-route","paths":["/api"],"strip_path":false,"service":{"name":"backend-m1gl"}}'
    Invoke-RestMethod -Uri "$KONG_ADMIN/routes" -Method POST `
        -ContentType "application/json" -Body $routeBody -ErrorAction Stop | Out-Null
    Write-Host "    OK - Route /api creee" -ForegroundColor Green
} catch {
    Write-Host "    INFO - Route deja existante" -ForegroundColor Gray
}

# 3. Plugin : Rate Limiting
Write-Host "[3] Activation Rate Limiting (100 req par minute)..." -ForegroundColor Cyan
try {
    Invoke-RestMethod -Uri "$KONG_ADMIN/services/backend-m1gl/plugins" -Method POST -Body @{
        name               = "rate-limiting"
        "config.minute"    = 100
        "config.hour"      = 1000
        "config.policy"    = "local"
    } -ErrorAction Stop | Out-Null
    Write-Host "    OK - Rate Limiting active (100/min, 1000/h)" -ForegroundColor Green
} catch {
    Write-Host "    INFO - Plugin deja configure" -ForegroundColor Gray
}

# 4. Plugin : CORS
Write-Host "[4] Activation CORS..." -ForegroundColor Cyan
try {
    Invoke-RestMethod -Uri "$KONG_ADMIN/services/backend-m1gl/plugins" -Method POST -Body @{
        name                     = "cors"
        "config.origins"         = "http://localhost:4200,http://localhost:4201,http://localhost:4202,http://localhost:4203"
        "config.methods"         = "GET,POST,PUT,DELETE,OPTIONS"
        "config.headers"         = "Authorization,Content-Type,Accept"
        "config.credentials"     = "true"
        "config.max_age"         = 3600
    } -ErrorAction Stop | Out-Null
    Write-Host "    OK - CORS configure" -ForegroundColor Green
} catch {
    Write-Host "    INFO - CORS deja configure" -ForegroundColor Gray
}

# 5. Route sante : /health
Write-Host "[5] Creation de la route /health..." -ForegroundColor Cyan
try {
    $healthBody = '{"name":"health-route","paths":["/health"],"service":{"name":"backend-m1gl"}}'
    Invoke-RestMethod -Uri "$KONG_ADMIN/routes" -Method POST `
        -ContentType "application/json" -Body $healthBody -ErrorAction Stop | Out-Null
    Write-Host "    OK - Route /health creee" -ForegroundColor Green
} catch {
    Write-Host "    INFO - Route /health deja existante" -ForegroundColor Gray
}

# Resume
Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "Kong API Gateway configure pour M1GL !" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "URLs importantes :" -ForegroundColor Yellow
Write-Host "  Kong Proxy  -> http://localhost:8000/api/cache/demo"
Write-Host "  Kong Admin  -> http://localhost:8001"
Write-Host "  Konga UI    -> http://localhost:1337"
Write-Host ""
Write-Host "Tests :" -ForegroundColor Yellow
Write-Host "  http://localhost:8000/api/cache/demo"
Write-Host "  http://localhost:8000/api/gateway/info"
Write-Host "  http://localhost:8000/api/logs/test"
Write-Host ""
