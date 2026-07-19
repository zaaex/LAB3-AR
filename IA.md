# Prompts Utilizados

1. *Diseño de Endpoints y Estructura REST:*
   > "Tengo un proyecto base en ASP.NET Core 10 con una estructura de arquitectura limpia (Application, Domain, Infrastructure, Web/UI). Necesito diseñar y exponer una API REST bajo /api/urls para la gestión de enlaces acortados. ¿Cómo puedo organizar los endpoints (GET, POST, DELETE, stats) usando Minimal APIs de forma limpia?"
   * *Propósito:* Definir la ubicación y diseño del endpoint de la API (LinkApiEndpoint.cs) sin interferir con la lógica de negocio ni las vistas Razor Pages del proyecto base.

2. *Implementación de Content Negotiation (JSON/XML):*
   > "¿Cómo puedo implementar soporte nativo de Content Negotiation en Minimal APIs de ASP.NET Core para que acepte tanto solicitudes JSON como XML en base a los encabezados Accept y Content-Type? Proporciona un ejemplo de serialización manual utilizando XmlSerializer y Results.Json para resolver un formato 406 Not Acceptable si el encabezado no es soportado."
   * *Propósito:* Obtener un patrón de negociación de contenido robusto y flexible para responder con el formato adecuado y validar tipos complejos como listas de objetos en XML.

3. *Validación de Datos y Deserialización Segura:*
   > "Para el endpoint POST /api/urls, ¿cuál es la mejor manera de leer y deserializar de forma segura el cuerpo de la petición si este puede venir en formato JSON o XML, previniendo errores de formato o payloads vacíos?"
   * *Propósito:* Asegurar que la lectura del stream de la petición no cause excepciones no controladas y que retorne un código de estado 400 Bad Request si la URL no es válida.

4. *Gestión de Errores y Códigos de Estado Estándar (REST):*
   > "Necesito validar que los códigos de respuesta cumplan estrictamente con las convenciones REST. Si un recurso con ID no existe en la base de datos al hacer GET o DELETE, ¿cómo debo capturar la excepción en el endpoint para retornar un 404 NotFound en lugar de un error interno 500?"
   * *Propósito:* Implementar bloques try-catch eficientes y mapear el flujo de excepciones (KeyNotFoundException) a los correspondientes códigos de respuesta HTTP (404 y 204).

5. *Pruebas de Integración y Casos de Borde:*
   > "¿Qué comandos puedo ejecutar para verificar que el Content Negotiation de mi API REST en local funciona correctamente para ambos formatos (JSON y XML), simulando además consultas no válidas para forzar el código 406?"
   * *Propósito:* Validar el correcto funcionamiento de los endpoints construidos frente a peticiones reales de clientes con diferentes preferencias de formato de datos.
