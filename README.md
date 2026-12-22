# Solución

API REST en .NET 6 con el CRUD de clientes y productos.


## Arquitectura

| Proyecto | Responsabilidad | Referencia a |
|---|---|---|
| Api | Controllers, middlewares y configuración | BL, DL, Dtos |
| BL | Reglas de negocio e interfaces de los repositorios | Dtos, Entities |
| DL | Repositorios en memoria | BL, Entities |
| Dtos | Contrato de la API y sus validadores | – |
| Entities | Entidades | – |
| Tests | Tests de componente | Api |

Api referencia a DL solo para registrar sus repositorios en el contenedor de dependencias.

## Qué se ha hecho

- **CRUD de clientes** completado, con `DocNum` único y formato de NIF validado con regex solo cuando `docType` es "nif".
- **CRUD de productos** con la misma estructura, validando `Id` y `ProductName`.
- **`GET /HealthCheck/KeepAlive`**, que devuelve 200 OK.
- **Validadores registrados por convención**, igual que los AppServices.
- **Tests de componente** de clientes y productos, que recorren desde el endpoint hasta el repositorio.
- **Gestión de errores centralizada** en un middleware, con respuestas `ProblemDetails`.
- **Logging estructurado** de peticiones, operaciones de negocio y errores, sin datos personales y con el mismo `traceId` que recibe el cliente en los errores.
- **Swagger** documentado a partir de los comentarios XML.

## Problemas encontrados y corregidos

| Problema | Solución |
|---|---|
| `ClientAppService` dependía de la clase `ClientIMRepository` (DIP) | Depende de `IClientRepository` |
| BL referenciaba a DL (DIP) | Las interfaces de los repositorios están en BL y es DL quien referencia a BL |
| Los errores de negocio eran `Exception` y acababan en un 500 | Excepciones de negocio que se traducen a 400, 404 o 409 |
| Los nombres de `ClientAppService` no describían su contenido | Campos, parámetros y variables renombrados |
| `ICrudRepository.cs` de BL contenía `ICrudAppService` | Archivo renombrado |
| Los namespaces no seguían las carpetas | Alineados |
| La validación del Id de cliente hablaba de "producto" | Mensaje corregido |

## Decisiones

- **Interfaces en BL y no en un proyecto de abstracciones.** El contrato queda junto a quien lo necesita, sin añadir otro proyecto a una solución pequeña.
- **Repositorios singleton con `lock`.** Guardan los datos en memoria, así que deben sobrevivir entre peticiones y admitir accesos simultáneos.
- **`DocNum` comprobado en dos sitios.** El AppService aplica la regla de negocio y el repositorio la garantiza al guardar, como haría un índice único en una base de datos.
- **Base común solo en los repositorios.** `InMemoryCrudRepository` evita repetir el CRUD. Los AppServices se parecen, pero con dos entidades no compensa otra abstracción; con una tercera la crearía.
- **Tests de componente antes que mocks.** Prueban también la inyección de dependencias, el middleware y la serialización.
- **Sin autenticación.** Es opcional en la prueba y complicaría probar la API. El siguiente paso sería JWT.

## Lo que se ha dejado como estaba

He respetado el contrato y la estructura del esqueleto para no romper a posibles consumidores ni mezclar la prueba con una migración. Esto es lo que propondría al equipo:

| Se mantiene | Mejora propuesta |
|---|---|
| `PUT` y `DELETE` reciben el Id en el cuerpo | `PUT /clients/{id}` y `DELETE /clients/{id}`. OpenAPI 3.0 no contempla un cuerpo en `DELETE` |
| `GetById(params object[])` | `GetById(int id)`, para detectar errores al compilar |
| `Dtos` depende de Autofac y FluentValidation | Llevar los validadores y su registro a BL, y dejar en `Dtos` solo el contrato |
| Interfaces síncronas | Pasarlas a `async` al incorporar una base de datos |
| .NET 6, ya sin soporte | Migrar a una versión LTS vigente |
| AutoMapper 12.0.1, con vulnerabilidades conocidas | Actualizarlo o sustituirlo por mapeos manuales |
| Redirección a HTTPS en toda la API | Excluir `KeepAlive` si el monitor llama por HTTP, porque recibe un 307 |

## Limitaciones conocidas

- **OpenAPI:** `soldAt` figura como `date-time`, aunque usa el formato `yyyy-MM-dd HH:mm:ss` del enunciado. Los campos obligatorios aparecen como opcionales, y los errores figuran como `application/json` aunque el middleware responde `application/problem+json`.
- **Mensajes de error:** los de negocio están en español, y los que genera ASP.NET (por ejemplo, un JSON mal formado), en inglés.

---

# Prueba técnica para Backend


Disponemos del esqueleto de una API con una arquitectura por capas con un CRUD (casi) funcional.
Lee el siguiente enunciado, y a continuación, los resultados que esperamos encontrar una vez entregada esta prueba técnica.
La API incluye un Swagger que mapea los controllers y sus EndPoints, puedes realizar las pruebas del CRUD desde el propio Swagger, pero siéntete libre de hacerlo desde Postman o cualquier otro entorno en el que te encuentres cómodo.

## _Enunciado_

Pero... ¡Un Junior nos ha borrado una pequeña parte del código por error! Por suerte hemos podido encontrar dónde se ubicaba este código, y hemos dejado algunos comentarios con TODOs por el código para que nos lo puedas rellenar y volver a hacer funcionar.

Por lo que hemos podido apreciar, se ha estropeado la inyección de dependencias del DL, algunos métodos del AppService (BL), otras pocas líneas del Repository (DL), entre otras cositas...
Si abres el "Task List" de VisualStudio o buscas por TODO en toda la solución, podrás encontrar todas las cosas a corregir.

La serialización de datos de un cliente, se vería reflejada tal que así:
```sh
{
	"id" : 12345,
	"docType" : "nif",
	"docNum" : "11223344E",
	"email" : "eromani@sample.com",
	"givenName" : "Enriqueta",
	"familyName1" : "Romani",
	"phone" : "668668668"
}
```

Si puedes dejar el CRUD funcionando (tal y como estaba antes del pequeño incidente...), ya nos habrás ayudado bastante!

Una vez te funcione el CRUD, estaría bien que pudieses implementar las siguientes mejoras al CRUD de clientes:
1. Comprobar que no se repita el DocNum con ningún otro usuario cuando se inserta (además del Id).
2. Validar que DocNum cumple el formato de NIF (8 dígitos y 1 letra) con un regex cuando el DocType es "nif". (Solo cuando es NIF, ignorar formato de NIE, CIF, etc.)
3. Implementar inversión de dependencias en la inyección del Repository en el AppService.
4. Refactorizar los nombres de las variables de ClientAppService. (El Junior estaba inspirado el día que creó esta clase...)

Necesitaríamos, que una vez tengas funcionando este CRUD, nos hagas uno exactamente igual para la entidad de Producto.
La serialización de datos de un producto, se vería reflejada tal que así:
```sh
{
	"id" : 1111111,
	"productName" : "Cristal ventanilla delantera",
	"productType" : 25,
	"numTerminal" : 933933933,
	"soldAt" : "2019-01-09 14:26:17"
}
```

Con que crees las validaciones para Id y ProductName, es más que suficiente.

Además, nos gustaría poder disponer de un controller llamado "HealthCheck", que tenga un EndPoint accesible con método Get cuyo nombre sea "KeepAlive", que simplemente devolverá un 200 OK, donde tendremos un servicio (que no debes implementar) que irá consultando que la API esté levantada en todo momento.

## _Resultados a evaluar_
1. Has podido intuir y rellenar el código que faltaba para que funcionase el CRUD de clientes.
2. Has podido implementar las mejoras (o algunas de ellas) solicitadas en el CRUD de clientes.
3. Has utilizado un buen naming convention en el refactor de ClientAppService.
4. Has podido implementar el CRUD de productos, basándote en el de clientes.
5. Has podido crear el controller de HealthCheck, con el EndPoint correspondiente.

## _Puntos extra_
1. Crear proyecto de Unit Testing donde pruebes las funciones CRUD.
2. Conseguir inyección de dependencias de validadores de forma genérica. (Parecido a la inyección de AppServices del Module de BL)
3. Coméntanos si has encontrado código mejorable en la prueba. (No cumple naming convention, se incumple algún principio SOLID, hay algo mal estructurado, etc.)