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
