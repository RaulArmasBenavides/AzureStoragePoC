# Azure Storage PoC with Azurite

Prueba de concepto con **Azurite** (emulador local de Azure Storage) y un microservicio .NET que se conecta localmente.

## Requisitos

- Docker Desktop instalado y corriendo
- .NET 8 SDK (opcional, solo si ejecutas localmente sin Docker)

## Estructura

```
C:\dev\azure
├── docker-compose.yml       # Configuración Docker (Azurite + Microservicio)
├── AzureStoragePoC/         # Microservicio .NET
│   ├── Controllers/         # API endpoints
│   ├── Services/            # Lógica de negocios (Blob, Queue, Table)
│   ├── Models/              # DTOs
│   └── Dockerfile           # Imagen del microservicio
└── README.md
```

## Cómo ejecutar

### 1. Con Docker Compose (Recomendado)

```bash
cd C:\dev\azure
docker-compose up --build
```

Esto inicia:
- **Azurite** en `http://127.0.0.1:10000-10002`
- **API** en `http://localhost:8080`

Swagger estará disponible en: `http://localhost:8080/swagger/ui/index.html`

### 2. Localmente (sin Docker)

```bash
cd C:\dev\azure\AzureStoragePoC
dotnet run
```

La API estará en `http://localhost:5000` (o el puerto que configure)

---

## Endpoints de la API

### **Blob Storage** (`/api/blob`)

#### Upload
```bash
POST /api/blob/upload?containerName=demo
Content-Type: application/json

{
  "name": "archivo.txt",
  "content": "Contenido del archivo"
}
```

#### Download
```bash
GET /api/blob/download?containerName=demo&blobName=archivo.txt
```

#### List
```bash
GET /api/blob/list?containerName=demo
```

#### Delete
```bash
DELETE /api/blob/delete?containerName=demo&blobName=archivo.txt
```

---

### **Queue Storage** (`/api/queue`)

#### Send Message
```bash
POST /api/queue/send?queueName=demo
Content-Type: application/json

{
  "message": "Hola desde la cola"
}
```

#### Receive Message
```bash
GET /api/queue/receive?queueName=demo
```

#### Delete Message
```bash
DELETE /api/queue/delete?queueName=demo&messageId=ID&popReceipt=RECEIPT
```

---

### **Table Storage** (`/api/table`)

#### Create Entity
```bash
POST /api/table/create?tableName=demo
Content-Type: application/json

{
  "partitionKey": "users",
  "rowKey": "user001",
  "name": "Juan Pérez",
  "email": "juan@example.com",
  "age": 30
}
```

#### Get Entity
```bash
GET /api/table/get?tableName=demo&partitionKey=users&rowKey=user001
```

#### List Entities
```bash
GET /api/table/list?tableName=demo
```

#### Update Entity
```bash
PUT /api/table/update?tableName=demo
Content-Type: application/json

{
  "partitionKey": "users",
  "rowKey": "user001",
  "name": "Juan Actualizado",
  "email": "juan.nuevo@example.com",
  "age": 31
}
```

#### Delete Entity
```bash
DELETE /api/table/delete?tableName=demo&partitionKey=users&rowKey=user001
```

---

## Probar con curl

### Blob Upload
```bash
curl -X POST "http://localhost:8080/api/blob/upload?containerName=demo" \
  -H "Content-Type: application/json" \
  -d '{"name":"test.txt","content":"Hello World"}'
```

### Queue Send
```bash
curl -X POST "http://localhost:8080/api/queue/send?queueName=demo" \
  -H "Content-Type: application/json" \
  -d '{"message":"Test message"}'
```

### Table Create
```bash
curl -X POST "http://localhost:8080/api/table/create?tableName=demo" \
  -H "Content-Type: application/json" \
  -d '{"partitionKey":"pk","rowKey":"rk","name":"Test","email":"test@test.com","age":25}'
```

---

## Detener y limpiar

```bash
# Detener contenedores
docker-compose down

# Detener y eliminar datos
docker-compose down -v
```

---

## Configuración de conexión

**Cadena de conexión a Azurite:**
```
DefaultEndpointsProtocol=http;AccountName=devstoreaccount1;AccountKey=Eby8vdM02xNOcqFlqUwJPLlmEtlCDXJ1OUzFT50uSRZ6IFsuFq2UVErCz4I6tq/K1SZFPTOtr/KBHBeksoGMGw==;BlobEndpoint=http://127.0.0.1:10000/devstoreaccount1;QueueEndpoint=http://127.0.0.1:10001/devstoreaccount1;TableEndpoint=http://127.0.0.1:10002/devstoreaccount1;
```

---

## Troubleshooting

### Error: Connection refused
- Verifica que Azurite esté corriendo: `docker ps | grep azurite`
- Si usas Docker Compose, la API debe conectarse a `http://azurite:10000` (no localhost)

### Puerto ya en uso
```bash
# Ocupado el 8080
docker ps
docker stop <container-id>
```

### Logs del contenedor
```bash
docker logs -f azure-storage-poc
docker logs -f azurite
```

---

## Próximos pasos

- Agregar autenticación y autorización
- Implementar versionado de APIs
- Agregar tests de integración
- Configurar CI/CD
- Agregar monitoreo y observabilidad
