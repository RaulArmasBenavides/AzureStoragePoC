# Script para probar la API de Azure Storage PoC

$BaseUrl = "http://localhost:8080/api"
$ContainerName = "demo"
$QueueName = "demo"
$TableName = "demo"

Write-Host "=== Azure Storage PoC API Testing ===" -ForegroundColor Cyan

# Función para hacer requests
function Invoke-ApiRequest {
    param(
        [string]$Method,
        [string]$Endpoint,
        [object]$Body = $null
    )

    $url = "$BaseUrl$Endpoint"
    Write-Host "➜ $Method $url" -ForegroundColor Yellow

    $params = @{
        Uri    = $url
        Method = $Method
    }

    if ($Body) {
        $params["Body"] = ($Body | ConvertTo-Json)
        $params["ContentType"] = "application/json"
    }

    try {
        $response = Invoke-RestMethod @params
        Write-Host "✓ Success" -ForegroundColor Green
        $response | ConvertTo-Json | Write-Host
    }
    catch {
        Write-Host "✗ Error: $($_.Exception.Message)" -ForegroundColor Red
    }

    Write-Host ""
}

# Test Blob Storage
Write-Host "`n=== BLOB STORAGE ===" -ForegroundColor Magenta

Invoke-ApiRequest -Method "POST" -Endpoint "/blob/upload?containerName=$ContainerName" -Body @{
    name    = "test.txt"
    content = "Este es un archivo de prueba creado a las $(Get-Date)"
}

Start-Sleep -Seconds 2

Invoke-ApiRequest -Method "GET" -Endpoint "/blob/list?containerName=$ContainerName"

Invoke-ApiRequest -Method "GET" -Endpoint "/blob/download?containerName=$ContainerName&blobName=test.txt"

# Test Queue Storage
Write-Host "`n=== QUEUE STORAGE ===" -ForegroundColor Magenta

Invoke-ApiRequest -Method "POST" -Endpoint "/queue/send?queueName=$QueueName" -Body @{
    message = "Mensaje de prueba en la cola - $(Get-Date)"
}

Start-Sleep -Seconds 2

Invoke-ApiRequest -Method "GET" -Endpoint "/queue/receive?queueName=$QueueName"

# Test Table Storage
Write-Host "`n=== TABLE STORAGE ===" -ForegroundColor Magenta

Invoke-ApiRequest -Method "POST" -Endpoint "/table/create?tableName=$TableName" -Body @{
    partitionKey = "users"
    rowKey       = "user001"
    name         = "Juan Pérez"
    email        = "juan@example.com"
    age          = 30
}

Start-Sleep -Seconds 2

Invoke-ApiRequest -Method "GET" -Endpoint "/table/list?tableName=$TableName"

Invoke-ApiRequest -Method "GET" -Endpoint "/table/get?tableName=$TableName&partitionKey=users&rowKey=user001"

Invoke-ApiRequest -Method "PUT" -Endpoint "/table/update?tableName=$TableName" -Body @{
    partitionKey = "users"
    rowKey       = "user001"
    name         = "Juan García"
    email        = "juan.garcia@example.com"
    age          = 31
}

Write-Host "`n=== Tests Completados ===" -ForegroundColor Green
