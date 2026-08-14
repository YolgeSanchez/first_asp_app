# 🧪 MiPrimerAPI

Taller práctico de creación y consumo de APIs con **ASP.NET Core**. El proyecto implementa una API RESTful propia para la gestión de productos, y además consume una API externa de usuarios (ReqRes) como ejemplo de integración con servicios de terceros.

## 📖 ¿Qué es una API?

Una API (Application Programming Interface) es un intermediario que permite que dos aplicaciones se comuniquen entre sí. Por ejemplo, cuando abrimos una app y vemos contenido cargado desde un servidor, estamos consumiendo una API.

## 🎯 Objetivos del taller

1. Crear una API propia con ASP.NET Core.
2. Organizar el código siguiendo buenas prácticas (Clean Code).
3. Conectar la API a una base de datos mediante Entity Framework Core.
4. Consumir una API externa desde nuestra propia aplicación.

## 🛠️ Tecnologías utilizadas

- **ASP.NET Core Web API** (.NET 10)
- **Entity Framework Core** (migraciones y acceso a datos)
- **SQL Server** (LocalDB)
- **HttpClient** para consumo de API externa
- API externa de prueba: [ReqRes](https://reqres.in/api/users)

## 📁 Estructura del proyecto

| Carpeta         | Contenido                             | Para qué sirve                                                                      |
| --------------- | ------------------------------------- | ----------------------------------------------------------------------------------- |
| `Controllers/`  | Controladores                         | Manejan las solicitudes HTTP (GET, POST, PUT, DELETE) y devuelven respuestas.       |
| `DTOs/`         | Data Transfer Objects                 | Clases para enviar/recibir datos sin exponer directamente las entidades del modelo. |
| `Models/`       | Modelos de datos                      | Representan las tablas de la base de datos.                                         |
| `Repositories/` | Interfaces y lógica de acceso a datos | Separan el acceso a datos del resto de la lógica de negocio.                        |
| `Services/`     | Lógica de negocio                     | Contienen las reglas del sistema, usando los repositorios.                          |
| `Data/`         | DbContext y configuración             | Define la conexión a la base de datos.                                              |

## 📡 Endpoints disponibles

### Productos

| Método | Endpoint            | Descripción                   |
| ------ | ------------------- | ----------------------------- |
| `GET`  | `/api/product`      | Obtiene todos los productos   |
| `GET`  | `/api/product/{id}` | Obtiene un producto por su ID |
| `POST` | `/api/product`      | Crea un nuevo producto        |

### Usuarios (API externa)

| Método | Endpoint              | Descripción                                                                  |
| ------ | --------------------- | ---------------------------------------------------------------------------- |
| `GET`  | `/api/external/users` | Consume la API externa de ReqRes y devuelve un listado de usuarios de prueba |

## 🧩 Modelo de datos

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

## 👥 Integrantes del grupo

| Nombre                          | Legajo/Matrícula |
| ------------------------------- | ---------------- |
| Keinel José feliz vasquez       | 2025-1384        |
| Jorge Raynieri Sanchez Pichardo | 2025-1023        |
| Romel Rojas                     | 2025-1022        |
| Reyson Armando Feliz Santana    | 2025-1386        |
