# Planificador de Excursión – Calorías y Peso

Este proyecto permite a los excursionistas calcular la combinación óptima de alimentos en función de calorías mínimas y peso máximo que pueden llevar, almacenando los resultados en un historial para revisarlos o eliminar.

---

## Características

- Agregar múltiples ítems con peso y calorías.
- Calcular la combinación de ítems que cumpla con las calorías mínimas sin exceder el peso máximo.
- Guardar los resultados en una base de datos SQLite.
- Ver historial de resultados con opciones de visualizar o eliminar.
- Frontend interactivo con HTML, Bootstrap y JS.
- Backend en .NET 7 con C# y Entity Framework Core (SQLite).

## Estructura del proyecto 

/PlanificadorExcursionistas
│
├─ /Data
│   └─ AppDbContext.cs          # Configuración EF y SQLite
├─ /Models
│   ├─ Item.cs                  # Modelo de ítem
│   ├─ SolveRequest.cs          # Modelo para enviar request
│   └─ History.cs               # Modelo para historial
│   └─ Result.cs                # Modelo para Result
├─ /Services
│   └─ calorias.cs # Lógica de cálculo
├─ index.html
├─ history.html
├─ index.js
├─ history.js
├─ Program.cs
├─ excursionistas.db            # SQLite (generado automáticamente)

## Funcionamiento 

El Backend se puede ejecutar con la linea de codigo: 

- dotnet run

en la ruta Prueba_tecnica/Back y su puerto es el 5052

el front se puede ejecutar con la linea de codigo:

npx serve . 

en la ruta Prueba_tecnica/Front y el puerto que utiliza es el 3000


## Escalabilidad de la Solución

La aplicación ha sido diseñada teniendo en cuenta la posibilidad de crecer y adaptarse a nuevas necesidades sin requerir una reestructuración completa:

## 1. Escalabilidad del Backend

Arquitectura modular: La lógica de cálculo de calorías y peso está encapsulada en la clase CalorieMinWeightSolver, lo que permite reutilizarla, mejorar algoritmos o integrar nuevas funcionalidades (como restricciones adicionales o distintos tipos de alimentos) sin afectar otros módulos.

Uso de Entity Framework Core: Permite cambiar de SQLite a otra base de datos más robusta (como SQL Server o PostgreSQL) sin modificar la lógica del negocio.

Endpoints RESTful: Los servicios expuestos (/solve, /history, /history/{id}) permiten que nuevas interfaces o clientes (web, móvil o API externas) se integren fácilmente.

## 2. Escalabilidad del Frontend

Separación de lógica y presentación: La interacción del usuario está manejada mediante index.js y history.js, permitiendo agregar nuevas vistas o componentes sin modificar el backend.

Uso de Bootstrap y diseño responsivo: La interfaz puede adaptarse a diferentes resoluciones y dispositivos sin cambios importantes.

Capacidad de manejar múltiples ítems: La tabla de ítems permite agregar dinámicamente cualquier cantidad de alimentos, y la lógica de envío al backend está preparada para procesar listas de tamaño variable.

## 3. Escalabilidad de Datos

Historial en base de datos: Los resultados se almacenan en SQLite, pero la estructura permite migrar a bases más grandes o en la nube para soportar múltiples usuarios y un historial más extenso.

JSON para detalles de los ítems: Cada registro guarda los ítems en formato JSON, permitiendo añadir nuevos atributos sin modificar la estructura de la tabla principal.

## 4. Consideraciones Futuras

Integración con autenticación de usuarios para manejar múltiples perfiles de excursionistas.

Implementación de un sistema de recomendaciones basado en perfiles y restricciones dietéticas.

Optimización del algoritmo para conjuntos de ítems más grandes o para cálculos en tiempo real en dispositivos móviles.
