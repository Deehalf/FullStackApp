# FullStackApp

Proyecto de ejemplo para el ejercicio final del curso.

## Descripción
Aplicación full-stack con cliente Blazor WebAssembly y servidor .NET Minimal API que expone un endpoint `/api/productlist`.

## Cómo Copilot ayudó en este proyecto
- Sugirió y aplicó cambios en el componente `ClientApp/Pages/FetchProducts.razor` para mejorar el manejo de errores, tiempo de espera y validación de la respuesta JSON.
- Actualizó la llamada a la API para apuntar a `/api/productlist` y, cuando fue necesario en desarrollo, a la URL absoluta del backend (`http://localhost:5257/api/productlist`).
- Proporcionó y añadió los modelos `Product` y `Category` en `ClientApp/Models/` y documentó sus propiedades para facilitar la serialización/deserialización con System.Text.Json.
- Añadió comentarios explicativos en `ServerApp/Program.cs` sobre CORS y la estructura del endpoint minimal API.
- Insertó documentación y comentarios en los archivos del cliente para aclarar el flujo de datos, estados UI (carga/errores) y el uso de `CancellationTokenSource`.

Estas contribuciones se hicieron de forma iterativa: edición de archivos, pruebas de lectura de la API, y ajustes para asegurar que el cliente pueda deserializar correctamente la respuesta del servidor.

## Ejecutar localmente
1. Iniciar el servidor:

```powershell
cd ServerApp
dotnet run
```

2. Iniciar el cliente (en otro terminal):

```powershell
cd ClientApp
dotnet run
```

Luego abrir el navegador en la URL indicada por el cliente.
