## Clientes API – .NET 8

## 1. Descripción General

Clientes  es una API REST desarrollada en .NET 8, orientada a la consulta de clientes. Diseñada siguiendo principios cloud-native, la API incorpora seguridad OAuth2/JWT, logging, manejo de errores y escalabilidad.

---

## 2. Arquitectura y Diseño

La solución se organiza en capas:

- Controllers: Exponen los endpoints HTTP y validan solicitudes.
- Services: Contienen la lógica de negocio.
- Repositories: Acceso a datos, utilizando mock de datos para pruebas.
- Models: Entidades y DTOs.

### Principios aplicados
- API
- Inyección de dependencias
- Manejo centralizado de errores
- Logging
- Preparada para escalar horizontalmente

---

## 3. Endpoints Disponibles

### Obtener cliente por ID
```http
http://localhost:5260/swagger/index.html

GET /cliente/get/v1/getcliente?id=2

--- Obtener token JWT

GET /cliente/get/v1/getJWT

--- Valida token JWT

GET /cliente/get/v1/test