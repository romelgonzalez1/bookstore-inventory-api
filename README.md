***

# Bookstore Inventory API

Este proyecto consiste en una API REST desarrollada en **.NET 10.0** para la gestión de inventario de librerías. El sistema maneja persistencia de datos en una base de datos relacional PostgreSQL (Neon) y realiza cálculos de precios de venta sugeridos integrándose con una API externa de tasas de cambio en tiempo real.

## Requisitos Previos

Para ejecutar y compilar este proyecto de forma local, es necesario contar con el siguiente software instalado:

*   **SDK de .NET 10.0** (o posterior).
*   **Docker Desktop** (opcional, necesario si se desea ejecutar la solución mediante contenedores).
*   Una instancia activa de **PostgreSQL** (se recomienda usar un proveedor serverless como Neon o Supabase) con la tabla inicial creada.

### Script de Creación de la Tabla

Antes de iniciar la aplicación, debe ejecutar el siguiente script SQL en su base de datos para crear la tabla `book` con las restricciones de integridad y reglas de negocio requeridas:

```sql
CREATE TABLE book (
    id SERIAL PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    author VARCHAR(255) NOT NULL,
    isbn VARCHAR(13) UNIQUE NOT NULL,
    cost_usd NUMERIC(10, 2) NOT NULL CHECK (cost_usd > 0),
    selling_price_local NUMERIC(10, 2) NULL,
    stock_quantity INT NOT NULL CHECK (stock_quantity >= 0),
    category VARCHAR(100) NOT NULL,
    supplier_country VARCHAR(2) NOT NULL,
    created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);
```

---

## Configuración del Entorno

La aplicación requiere configurar la cadena de conexión a la base de datos PostgreSQL. Modifique el archivo `appsettings.json` (o `appsettings.Development.json`) en la raíz del proyecto para incluir sus credenciales:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Host=su-host-de-postgres;Port=5432;Database=postgres;Username=postgres;Password=su_contraseña;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

---

## Pasos de Instalación y Ejecución

### Ejecución Local mediante CLI

1.  Clone el repositorio en su máquina local:
    ```bash
    git clone https://github.com/romelgonzalez1/bookstore-inventory-api.git
    cd bookstore-inventory-api
    ```
2.  Restaure las dependencias del proyecto:
    ```bash
    dotnet restore
    ```
3.  Compile y ejecute la aplicación:
    ```bash
    dotnet run
    ```
4.  Acceda a la interfaz de documentación interactiva de Swagger:
    *   `http://localhost:5057/swagger` (o el puerto asignado en su salida de consola).

### Ejecución mediante Docker Compose

La solución incluye soporte para Docker y Docker Compose para facilitar su despliegue aislado:

1.  Construya la imagen y levante el contenedor:
    ```bash
    docker-compose up --build -d
    ```
2.  La API estará disponible en la siguiente URL local:
    *   `http://localhost:8080/swagger`
3.  Para detener el contenedor ejecute:
    ```bash
    docker-compose down
    ```

---

## Ejemplos de Uso de los Endpoints

A continuación se detallan los endpoints disponibles basados en la colección de Postman provista.

### 1. Crear Libro
*   **Método:** `POST`
*   **Ruta:** `/books`
*   **Cuerpo (JSON):**
    ```json
    {
      "title": "Cien años de soledad",
      "author": "Gabriel García Márquez",
      "isbn": "9780307474728",
      "costUsd": 18.50,
      "stockQuantity": 30,
      "category": "Realismo Mágico",
      "supplierCountry": "CO"
    }
    ```

### 2. Listar Libros (con Paginación Opcional)
*   **Método:** `GET`
*   **Ruta:** `/books?page=1&pageSize=5`
*   *Nota: Si se omiten los parámetros de consulta `page` y `pageSize`, se retornará el listado completo de la base de datos.*

### 3. Buscar por ID
*   **Método:** `GET`
*   **Ruta:** `/books/{id}`

### 4. Buscar por Categoría
*   **Método:** `GET`
*   **Ruta:** `/books/search?category=Fantasia`

### 5. Buscar Libros con Stock Bajo
*   **Método:** `GET`
*   **Ruta:** `/books/low-stock?threshold=10`

### 6. Actualizar Libro (Soporta Actualización Parcial)
*   **Método:** `PUT`
*   **Ruta:** `/books/{id}`
*   **Cuerpo (JSON):** *(Se pueden enviar únicamente los campos que se deseen actualizar)*
    ```json
    {
      "title": "Cien años de soledad - Edición Ilustrada",
      "stockQuantity": 45
    }
    ```

### 7. Eliminar Libro
*   **Método:** `DELETE`
*   **Ruta:** `/books/{id}`
*   **Respuesta Exitosa:** `204 No Content`

### 8. Calcular Precio de Venta Sugerido (Integración Externa)
*   **Método:** `POST`
*   **Ruta:** `/books/{id}/calculate-price`
*   **Descripción:** Consulta la tasa de cambio USD a la moneda local (según el país de origen del proveedor) consumiendo un servicio externo, aplica un 40% de margen de ganancia sobre el costo local, actualiza la base de datos y retorna el cálculo detallado.
*   **Respuesta Exitosa (JSON):**
    ```json
    {
      "bookId": 1,
      "costUsd": 18.50,
      "exchangeRate": 3059.01,
      "costLocal": 56591.69,
      "marginPercentage": 40,
      "sellingPriceLocal": 79228.37,
      "currency": "COP",
      "calculationTimestamp": "2026-08-21T04:26:25.150Z"
    }
    ```

---

## Integración con Postman

En el repositorio se encuentra disponible la carpeta `/Postman` que contiene los archivos necesarios para la ejecución y testeo rápido de la API:

1.  **`Nextep - Bookstore API.postman_collection.json`**: Contiene la colección con todas las peticiones preparadas.
2.  **`Vercel.postman_environment.json`**: Contiene las variables de entorno necesarias para ejecutar las peticiones apuntando al entorno de producción desplegado.

### Pasos para Importar en Postman:
1.  Abra Postman y haga clic en **Import**.
2.  Seleccione los archivos `.json` ubicados en la carpeta `/Postman` de este proyecto.
3.  Seleccione el entorno **Vercel** en la esquina superior derecha.
4.  Configure el valor actual de la variable `base_url` con la dirección de despliegue correspondiente.

***
