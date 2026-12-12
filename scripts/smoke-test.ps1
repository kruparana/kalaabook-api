param(
    [string]$BaseUrl = "http://localhost:5000"
)

$ErrorActionPreference = "Stop"

Write-Host "1. Checking /api/v1/health..." -ForegroundColor Cyan
$health = Invoke-RestMethod "$BaseUrl/api/v1/health"
Write-Host "   Status: $($health.status)" -ForegroundColor Green

Write-Host "2. Checking /api/v1/locations/cities..." -ForegroundColor Cyan
$cities = Invoke-RestMethod "$BaseUrl/api/v1/locations/cities"
Write-Host "   Cities: $($cities.Count) (first: $($cities[0].nameEn), areas: $($cities[0].areas.Count))" -ForegroundColor Green

Write-Host "3. Checking /api/v1/categories..." -ForegroundColor Cyan
$categories = Invoke-RestMethod "$BaseUrl/api/v1/categories"
Write-Host "   Categories: $($categories.Count) ($($categories.nameEn -join ', '))" -ForegroundColor Green

Write-Host "4. Checking /openapi/v1.json..." -ForegroundColor Cyan
$openapi = Invoke-RestMethod "$BaseUrl/openapi/v1.json"
Write-Host "   OpenAPI paths: $($openapi.paths.PSObject.Properties.Count)" -ForegroundColor Green

Write-Host "`nAll public smoke tests passed!" -ForegroundColor Green
