# Invoices API - Test Consalud

API REST desarrollada para gestión de facturas con autenticación por API Key.

## Características

- **Framework**: .NET 8.0
- **Autenticación**: API Key via header `X-API-Key`
- **Documentación**: Swagger
- **Patrón**: Repository Pattern
- **Base de datos**: JSON file (JsonEjemplo.json)

## Endpoints Disponibles

### 1. Obtener todas las facturas
- **GET** `/api/invoices`
- Retorna lista completa de facturas con totales calculados

### 2. Obtener facturas por RUT de comprador
- **GET** `/api/invoices/buyer/{buyerRut}`

### 3. Obtener comprador con más compras
- **GET** `/api/invoices/top-buyer`

### 4. Obtener resumen de compras por comprador
- **GET** `/api/invoices/buyers-summary`

### 5. Obtener facturas agrupadas por comuna
- **GET** `/api/invoices/grouped-by-comuna`

### 6. Obtener facturas por comuna específica
- **GET** `/api/invoices/comuna/{comuna}`
