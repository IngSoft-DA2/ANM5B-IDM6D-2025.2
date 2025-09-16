# PAC de tecnología 1: Festival de Cine Montevideo

## Descripción del proyecto

Este proyecto consiste en el desarrollo de una API REST para gestionar un festival de cine ficticio llamado "Festival de Cine Montevideo". La API permitirá administrar películas, directores, categorías, jurados y las votaciones del festival.

### Contexto del negocio

El Festival de Cine Montevideo es un evento anual que se realiza en la capital uruguaya y reúne a cineastas, críticos y amantes del cine de toda la región. El festival cuenta con varias categorías de competencia:

- **Ficción**: Películas de narrativa tradicional
- **Documental**: Obras documentales de cualquier duración
- **Cortometraje**: Películas de hasta 30 minutos
- **Cine Latinoamericano**: Obras producidas en países de América Latina
- **Primera Obra**: Para directores debutantes

Cada año, un jurado especializado evalúa las películas participantes y otorga premios en diferentes categorías. El sistema debe permitir registrar películas, gestionar la información de directores, administrar el jurado y procesar las votaciones.

## Objetivos de la prueba

Deberán completar tanto la documentación como la implementación de esta API, incluyendo:

1. **Análisis de Requerimientos**: Identificar endpoints faltantes basándose en la lógica de negocio
2. **Documentación**: Completar la especificación de la API
3. **Implementación**: Desarrollar al menos uno de los endpoints faltantes en .NET, analizar la calidad del código existente y proponer mejoras de refactoring donde sea necesario

## Especificación de la API (Incompleta)

### Endpoints implementados

#### Películas

**GET /movies**
- Obtiene la lista de todas las películas registradas
- Parámetros de query opcionales: `category`, `year`, `director`
- Respuesta: Array de objetos película

**GET /movies/{id}**
- Obtiene los detalles de una película específica
- Respuesta: Objeto película completo

**POST /movies**
- Registra una nueva película en el festival
- Body: Objeto película (título, año, duración, sinopsis, etc.)

#### Directores

**GET /directors**
- Lista todos los directores registrados
- Parámetros de query: `country`, `experience_level`

**GET /directors/{id}**
- Obtiene información detallada de un director

### Modelos de Datos

#### Película
```json
{
  "id": "string",
  "title": "string",
  "year": "number",
  "duration": "number",
  "synopsis": "string",
  "category": "string",
  "directorId": "string",
  "country": "string",
  "language": "string",
  "isFirstWork": "boolean",
  "registrationDate": "datetime",
  "status": "string"
}
```

#### Director
```json
{
  "id": "string",
  "name": "string",
  "lastName": "string",
  "birthDate": "datetime",
  "nationality": "string",
  "biography": "string",
  "experienceLevel": "string",
  "filmography": "array"
}
```

## Tareas a realizar

### 1. Análisis de requerimientos
Basándose en la lógica de negocio del festival, identificar qué endpoints faltan para que el sistema sea funcional. Considerar:

- ¿Cómo se registran los jurados?
- ¿Cómo se procesan las votaciones?
- ¿Cómo se consultan los resultados?
- ¿Cómo se gestionan las categorías?
- ¿Qué reportes necesita el festival?

### 2. Documentación a completar
- Especificar todos los endpoints faltantes
- Definir códigos de error y respuestas
- Documentar modelos de datos faltantes
- Agregar ejemplos de requests y responses

### 3. Implementación
- Desarrollar los endpoints faltantes en .NET
- Implementar validaciones de negocio
- Agregar manejo de errores

### No olviden incluir:
- Nombre y número de estudiante en el readme.md principal
- Documentar todas las decisiones tomadas
- En el caso de uso, modelo de IA utilizado para complementar el desarrollo

## Estructura del proyecto

El proyecto incluye una implementación base en la carpeta `FestivalMontevideo.API/` que contiene:

- **Modelos**: `Director` y `Movie` con validaciones básicas
- **Controladores**: Endpoints CRUD para películas y directores
- **Base de datos**: SQLite con datos de ejemplo
- **Documentación**: Swagger UI integrado

### Cómo ejecutar el proyecto con cmd

```bash
cd FestivalMontevideo.API
dotnet restore
dotnet run
```