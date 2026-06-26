# Guion — Video de Evidencia del Taller de Patrones de Diseño
**Autor:** Johann Calva  
**Duración estimada:** 6–8 minutos  
**Herramientas:** Visual Studio / VS Code + navegador web + terminal

---

## Preparación previa al video (no grabar)

- [ ] Tener el proyecto abierto en el IDE
- [ ] Tener el navegador cerrado (para partir desde cero y demostrar el Singleton)
- [ ] Tener la terminal lista en la raíz del proyecto (`DesignPatterns/`)
- [ ] Confirmar que `dotnet run` compila sin errores
- [ ] Tener GitHub abierto en el repositorio personal

---

## PARTE 1 — Presentación del código (≈ 2 min)

### 1.1 Introducción (15 seg)

> "Hola, soy Johann Calva. En este video voy a demostrar la implementación de los patrones de diseño aplicados al taller de gestión de automóviles de Codificando Con Patrones Cía. Ltda."

---

### 1.2 Mostrar `Factories/IVehicleFactory.cs` (20 seg)

**Abrir el archivo. Señalar con el cursor:**

> "Aquí tenemos la interfaz `IVehicleFactory`, que es la base del **patrón Factory Method**. Define un único método `CreateVehicle()` que retorna un `Vehicle`. Esta interfaz permite que el `HomeController` no conozca qué clase concreta está creando."

---

### 1.3 Mostrar `Factories/MustangFactory.cs` y `EscapeFactory.cs` (25 seg)

**Abrir `MustangFactory.cs` primero:**

> "Cada factory concreto implementa `IVehicleFactory`. El `MustangFactory` usa el `CarBuilder` para crear un Ford Mustang con los valores por defecto."

**Abrir `EscapeFactory.cs`:**

> "El `EscapeFactory` es el nuevo modelo que se solicitó — el Ford Escape. Para agregarlo, solo creé esta clase. No modifiqué ningún código existente, lo que cumple el principio **Open/Closed** de SOLID."

---

### 1.4 Mostrar `ModelBuilders/CarBuilder.cs` (30 seg)

**Abrir el archivo. Señalar las líneas clave:**

> "Este es el **patrón Builder**. Tiene valores por defecto para color, marca, modelo y — aquí está la parte importante — el año se asigna automáticamente con `DateTime.Now.Year`."

**Señalar el método `Build()`:**

> "El método `Build()` tiene la corrección del bug que había en el código original: los parámetros estaban invertidos, pasaba `(color, model, brand)` en lugar de `(color, brand, model)`. Ahora están en el orden correcto. Y si en el siguiente sprint se necesitan 20 propiedades más, solo agrego métodos `setX()` aquí, sin tocar el controlador ni el modelo `Car`."

---

### 1.5 Mostrar `Infraestructure/Singleton/MemoryCollection.cs` (25 seg)

**Abrir el archivo:**

> "Este es el **patrón Singleton**. El constructor es privado, y la propiedad estática `Instance` garantiza que solo exista una colección en memoria durante toda la ejecución de la aplicación. Esto resuelve el bug crítico: el repositorio era `Transient`, lo que creaba una lista vacía en cada request. Ahora todos los repositorios comparten esta única instancia."

---

### 1.6 Mostrar `Controllers/HomeController.cs` (20 seg)

**Abrir el archivo. Señalar el constructor y los métodos `AddMustang`, `AddExplorer`, `AddEscape`:**

> "Finalmente, en el `HomeController` ya no hay ningún `new Car(...)`. El controlador recibe `IVehicleRepository` por inyección de dependencias y usa `IVehicleFactory` para crear vehículos. Está completamente desacoplado de las implementaciones concretas."

---

## PARTE 2 — Demostración en el navegador (≈ 3.5 min)

### 2.1 Iniciar la aplicación (20 seg)

**Abrir la terminal, ejecutar:**
```
dotnet run
```

**Mostrar la URL en la terminal y abrir el navegador:**

> "Iniciamos la aplicación con `dotnet run`. Abro el navegador en `https://localhost:[puerto]`. La tabla de vehículos está vacía."

---

### 2.2 Agregar un Mustang (25 seg)

**Hacer clic en "Add Mustang":**

> "Hago clic en Add Mustang. Aparece un Ford Mustang, color rojo, y — aquí está el Builder trabajando — el año es 2026, el año actual, asignado automáticamente."

---

### 2.3 Probar el Singleton (30 seg)

**Hacer clic en "Add Explorer":**

> "Ahora agrego un Explorer. Observen que el Mustang sigue en la tabla. Esto prueba que el **Singleton** está funcionando: aunque el repositorio es Transient y se crea una nueva instancia en cada request, todos acceden a la misma `MemoryCollection`. En el código original, al agregar el Explorer la lista aparecía vacía porque era una instancia nueva."

---

### 2.4 Probar el nuevo modelo Escape (20 seg)

**Hacer clic en "Add Escape":**

> "Agrego el nuevo modelo — el Ford Escape. Aparece correctamente. Este fue el requerimiento del Arquitecto: introducir un nuevo modelo sin modificar código existente. Solo creé `EscapeFactory`, y listo."

---

### 2.5 Probar Start Engine y Add Gas (40 seg)

**Hacer clic en "Start Engine" en el Mustang — debería fallar por falta de gas:**

> "Si intento encender el motor directamente, obtengo un error porque el tanque está vacío. Primero necesito llenar el tanque."

**Hacer clic en "Llenar tanque" (Add Gas) para el Mustang:**

> "Agrego gas al Mustang."

**Hacer clic en "Start Engine" nuevamente:**

> "Ahora el motor enciende correctamente."

**Hacer clic en "Stop Engine":**

> "Y lo apago."

---

### 2.6 Recargar la página (15 seg)

**Presionar F5 o recargar el navegador:**

> "Recargo la página. Los tres vehículos siguen ahí. Esto confirma que el **Singleton** mantiene el estado entre requests HTTP. El estado en memoria sobrevive las recargas."

---

## PARTE 3 — Mostrar el repositorio en GitHub (≈ 1 min)

### 3.1 Mostrar git log (20 seg)

**En la terminal:**
```
git log --oneline
```

> "Aquí vemos el historial de commits del taller con los cambios implementados."

---

### 3.2 Mostrar el repositorio en GitHub (40 seg)

**Abrir el repositorio personal en GitHub:**

> "El código está subido en mi repositorio personal de GitHub."

**Navegar a las carpetas clave:**
- `DesignPatterns/Factories/` — mostrar los 4 archivos
- `DesignPatterns/ModelBuilders/CarBuilder.cs`
- `DesignPatterns/Infraestructure/Singleton/MemoryCollection.cs`

> "Pueden ver que cada archivo tiene comentarios XML que documentan el patrón y el motivo de la decisión de diseño."

---

## Cierre (10 seg)

> "Eso es todo. Se implementaron cuatro patrones de diseño: **Singleton** para la persistencia en memoria, **Repository** para desacoplar la capa de datos, **Builder** para la construcción configurable de vehículos con propiedades por defecto, y **Factory Method** para agregar nuevos modelos sin modificar código existente. Gracias."

---

## Checklist final antes de publicar el video

- [ ] La tabla muestra el año correcto (2026) en todos los vehículos
- [ ] Se demostró que el Singleton mantiene el estado (múltiples vehículos persisten entre requests)
- [ ] Se mostró el Ford Escape como modelo nuevo
- [ ] Se mostró Start Engine con y sin gasolina
- [ ] Se mostró el código en GitHub con comentarios
- [ ] El audio es claro y el código es legible en pantalla (zoom si es necesario)
