# Festival de Cine Montevideo - API

## Descripción

Esta es la implementación base de la API REST para el Festival de Cine Montevideo. El proyecto está intencionalmente incompleto.

## Estructura del proyecto

```
FestivalMontevideo.API/
├── Controllers/
│   ├── DirectorsController.cs    # CRUD para directores
│   └── MoviesController.cs       # CRUD para películas
├── Data/
│   └── FestivalDbContext.cs      # Contexto de Entity Framework
├── Models/
│   ├── Director.cs               # Modelo Director
│   └── Movie.cs                  # Modelo Movie
├── Program.cs                    # Configuración de la aplicación
└── appsettings.json             # Configuración de la base de datos
```

## Tecnologías utilizadas

- **.NET 9.0**
- **Entity Framework Core**
- **Swagger/OpenAPI** para documentación
- **ASP.NET Core Web API**

## Cómo ejecutar

1. Asegúrate de tener .NET 9.0 instalado
2. Navega al directorio del proyecto
3. Ejecuta los siguientes comandos:

```bash
dotnet restore
dotnet build
dotnet run
```

4. Ir a `http://localhost:5084/swagger/index.html` para ver la documentación de la API

## Endpoints disponibles

### Películas (Movies)
- `GET /api/movies` - Obtener todas las películas (con filtros opcionales)
- `GET /api/movies/{id}` - Obtener una película específica
- `POST /api/movies` - Crear una nueva película
- `PUT /api/movies/{id}` - Actualizar una película
- `DELETE /api/movies/{id}` - Eliminar una película

### Directores (Directors)
- `GET /api/directors` - Obtener todos los directores (con filtros opcionales)
- `GET /api/directors/{id}` - Obtener un director específico
- `POST /api/directors` - Crear un nuevo director
- `PUT /api/directors/{id}` - Actualizar un director
- `DELETE /api/directors/{id}` - Eliminar un director

## Base de datos

La aplicación utiliza SQLite como base de datos. El archivo `festival.db` se crea automáticamente la primera vez que ejecutas la aplicación.

### Datos de prueba

El sistema incluye datos de ejemplo:
- 3 directores con diferentes niveles de experiencia
- 3 películas de diferentes categorías

## Tareas pendientes

Deben completar:

1. **Análisis de Requerimientos**: Identificar qué endpoints faltan
2. **Documentación**: Completar la especificación de la API
3. **Implementación**: Desarrollar los endpoints faltantes
4. **Refactoring**: Analizar y mejorar el código existente

## Notas para el desarrollo

- El código actual tiene algunas áreas que podrían mejorarse
- Faltan validaciones de negocio importantes
- No hay manejo de errores robusto
- Falta documentación en algunos métodos
- Los endpoints actuales son básicos y podrían optimizarse
