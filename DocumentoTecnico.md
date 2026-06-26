# Documento Técnico — Taller de Patrones de Diseño
**Autor:** Johann Calva  
**Fecha:** 2026-06-22  
**Curso:** Codificando Con Patrones Cía. Ltda. — Workshop

---

## 1. Identificación del problema

### 1.1 Contexto

El aplicativo de gestión de automóviles presentaba una serie de defectos técnicos y carencias funcionales que impedían su correcto funcionamiento. A continuación se describen los problemas identificados con sus respectivas restricciones y limitaciones.

---

### 1.2 Problemas encontrados

#### Problema 1 — Repository con pérdida de estado entre requests (Bug crítico)

**Descripción técnica:**  
`MyVehiclesRepository` era registrado en el contenedor de inyección de dependencias con tiempo de vida `Transient`, lo que significa que ASP.NET Core creaba una nueva instancia del repositorio por cada petición HTTP. Cada instancia inicializaba su propia colección `List<Vehicle>` vacía en el constructor, por lo que los vehículos agregados en una petición no estaban disponibles en la siguiente.

```csharp
// Código original — problema de estado efímero
public class MyVehiclesRepository : IVehicleRepository
{
    private readonly ICollection<Vehicle> _memoryCollection;

    public MyVehiclesRepository()
    {
        _memoryCollection = new List<Vehicle>(); // nueva lista vacía en cada request
    }
}
```

**Restricción:** El equipo de base de datos no tenía lista la migración de esquema, por lo que no era posible persistir en BD. Se requería una solución temporal en memoria que sobreviviera múltiples requests.

---

#### Problema 2 — Parámetros invertidos en `CarBuilder.Build()`

**Descripción técnica:**  
El constructor de `Car` declara los parámetros en el orden `(color, brand, model)`, pero el método `Build()` del `CarBuilder` los pasaba invertidos `(color, model, brand)`, causando que todos los vehículos creados via el builder tuvieran la marca y el modelo intercambiados.

```csharp
// Constructor de Car
public Car(string color, string brand, string model) : base(color, brand, model) { }

// Bug en CarBuilder — brand y model están invertidos
public Vehicle Build()
{
    return new Car(color, model, brand); // ← INCORRECTO
}
```

---

#### Problema 3 — HomeController acoplado a constructores concretos

**Descripción técnica:**  
El controlador instanciaba directamente la clase `Car` con `new Car(...)`. Esto viola el principio de **Open/Closed** (SOLID): cada vez que se requería agregar un nuevo modelo, era necesario modificar el `HomeController`, aumentando el riesgo de regresiones y acoplando el controlador a los detalles de construcción de vehículos.

```csharp
// Código original — HomeController conoce los detalles de construcción
public IActionResult AddMustang()
{
    _vehicleRepository.AddVehicle(new Car("red", "Ford", "Mustang"));
    return Redirect("/");
}
```

---

#### Problema 4 — Ausencia de propiedades por defecto y propiedad `Year`

**Descripción técnica:**  
El modelo `Vehicle` no tenía propiedad `Year`. El equipo de negocio requería que el año actual fuera asignado automáticamente, junto con 20 propiedades adicionales que se definirían en el siguiente sprint. Agregar cada propiedad directamente al constructor haría crecer exponencialmente la firma del mismo, haciéndolo frágil e ilegible.

---

#### Problema 5 — Ausencia de Factory Method para nuevos modelos

**Descripción técnica:**  
El Arquitecto de Software anticipó la incorporación de nuevos modelos de vehículos. Sin un patrón de creación centralizado, cada nuevo modelo requería modificar el `HomeController` y duplicar la lógica de inicialización, violando el principio de **Single Responsibility**.

---

## 2. Selección de patrones de diseño

### 2.1 Patrón Singleton — `MemoryCollection`

**Problema que resuelve:** Pérdida de estado entre requests HTTP (Problema 1).

**Justificación:**  
El patrón Singleton garantiza que exista una única instancia de `MemoryCollection` durante todo el ciclo de vida de la aplicación. Al hacer que `MyVehiclesRepository` acceda siempre a `MemoryCollection.Instance`, todos los repositorios (sin importar cuántas instancias Transient cree el DI) comparten la misma colección de vehículos en memoria.

**Diagrama UML:**

```mermaid
classDiagram
    class MemoryCollection {
        -static MemoryCollection _instance
        +ICollection~Vehicle~ Vehicles
        -MemoryCollection()
        +static MemoryCollection Instance
    }

    class MyVehiclesRepository {
        -MemoryCollection _memoryCollection
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
        +GetVehicles() ICollection~Vehicle~
    }

    MyVehiclesRepository --> MemoryCollection : usa instancia única
    MemoryCollection o-- MemoryCollection : _instance (self-reference)
```

---

### 2.2 Patrón Repository — `IVehicleRepository`

**Problema que resuelve:** Desacoplamiento de la capa de datos y testabilidad sin base de datos (Problema 1, restricción de BD).

**Justificación:**  
El patrón Repository abstrae el origen de datos detrás de una interfaz (`IVehicleRepository`). Cuando el equipo de base de datos tenga listo el esquema, bastará con registrar `DBVehicleRepository` en lugar de `MyVehiclesRepository` en el contenedor DI, sin ningún cambio en el controlador ni en los casos de uso.

**Diagrama UML:**

```mermaid
classDiagram
    class IVehicleRepository {
        <<interface>>
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }

    class MyVehiclesRepository {
        -MemoryCollection _memoryCollection
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }

    class DBVehicleRepository {
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }

    class HomeController {
        -IVehicleRepository _vehicleRepository
    }

    IVehicleRepository <|.. MyVehiclesRepository : implementa
    IVehicleRepository <|.. DBVehicleRepository : implementa
    HomeController --> IVehicleRepository : depende de interfaz
```

---

### 2.3 Patrón Builder — `CarBuilder`

**Problema que resuelve:** Propiedad `Year` por defecto, propiedades adicionales de sprint futuro, y bug de parámetros invertidos (Problemas 2 y 4).

**Justificación:**  
El patrón Builder permite construir objetos complejos paso a paso mediante una interfaz fluida. Al centralizar la construcción en `CarBuilder`, se consigue:

- **Valores por defecto declarativos:** `year = DateTime.Now.Year` se asigna automáticamente sin tocar el controlador.
- **Extensibilidad para el sprint futuro:** agregar una de las 20 propiedades futuras solo requiere añadir un campo privado y un método `setX()` en `CarBuilder`, sin cambiar el constructor de `Car` ni el `HomeController`.
- **Corrección del bug:** el orden correcto de parámetros está encapsulado en un único lugar.

**Diagrama UML:**

```mermaid
classDiagram
    class CarBuilder {
        -string color = "red"
        -string brand = "Ford"
        -string model = "Mustang"
        -int year = DateTime.Now.Year
        +setColor(string) CarBuilder
        +setBrand(string) CarBuilder
        +setModel(string) CarBuilder
        +setYear(int) CarBuilder
        +Build() Vehicle
    }

    class Car {
        +Car(string color, string brand, string model)
        +int Tires = 4
    }

    class Vehicle {
        +Guid ID
        +string Color
        +string Brand
        +string Model
        +int Year
        +double Gas
        +double FuelLimit
    }

    CarBuilder ..> Car : crea
    Car --|> Vehicle : hereda
```

**Uso:**

```csharp
// Crear un Mustang con año actual (por defecto)
Vehicle mustang = new CarBuilder()
    .setColor("red")
    .setBrand("Ford")
    .setModel("Mustang")
    .Build();

// El año se asigna automáticamente
// Para sprint futuro: solo agregar .setNuevaPropiedad(valor)
```

---

### 2.4 Patrón Factory Method — `IVehicleFactory`

**Problema que resuelve:** Acoplamiento del controlador a constructores concretos y necesidad de introducir nuevos modelos sin modificar código existente (Problemas 3 y 5).

**Justificación:**  
El patrón Factory Method define una interfaz para crear objetos, pero deja que las subclases decidan qué clase concreta instanciar. Esto permite:

- **Open/Closed Principle:** agregar el Ford Escape solo requirió crear `EscapeFactory`. No se modificó ningún código existente.
- **Single Responsibility:** cada factory es responsable de construir un único tipo de vehículo.
- **Escalabilidad:** el Arquitecto puede añadir futuros modelos (Bronco, Ranger, etc.) creando una nueva clase factory sin riesgo de regresar defectos en los modelos existentes.

**Diagrama UML:**

```mermaid
classDiagram
    class IVehicleFactory {
        <<interface>>
        +CreateVehicle() Vehicle
    }

    class MustangFactory {
        +CreateVehicle() Vehicle
    }

    class ExplorerFactory {
        +CreateVehicle() Vehicle
    }

    class EscapeFactory {
        +CreateVehicle() Vehicle
    }

    class HomeController {
        -IVehicleRepository _vehicleRepository
        +AddMustang() IActionResult
        +AddExplorer() IActionResult
        +AddEscape() IActionResult
    }

    IVehicleFactory <|.. MustangFactory : implementa
    IVehicleFactory <|.. ExplorerFactory : implementa
    IVehicleFactory <|.. EscapeFactory : implementa
    HomeController ..> IVehicleFactory : usa
    MustangFactory ..> CarBuilder : usa
    ExplorerFactory ..> CarBuilder : usa
    EscapeFactory ..> CarBuilder : usa
```

**Uso en HomeController:**

```csharp
// Agregar Escape — sin modificar lógica existente de Mustang/Explorer
public IActionResult AddEscape()
{
    IVehicleFactory factory = new EscapeFactory();
    _vehicleRepository.AddVehicle(factory.CreateVehicle());
    return Redirect("/");
}
```

---

## 3. Propuesta técnica — Arquitectura final

### 3.1 Estructura del proyecto

```
DesignPatterns/
├── Controllers/
│   └── HomeController.cs          ← usa IVehicleFactory, IVehicleRepository
├── Factories/
│   ├── IVehicleFactory.cs         ← Factory Method (interfaz)
│   ├── MustangFactory.cs          ← Factory concreto
│   ├── ExplorerFactory.cs         ← Factory concreto
│   └── EscapeFactory.cs           ← Factory concreto (nuevo modelo)
├── ModelBuilders/
│   └── CarBuilder.cs              ← Builder Pattern (con Year por defecto)
├── Models/
│   ├── Vehicle.cs                 ← agrega propiedad Year
│   ├── Car.cs
│   └── ...
├── Repositories/
│   ├── IVehicleRepository.cs      ← Repository Pattern (interfaz)
│   ├── MyVehiclesRepository.cs    ← implementación en memoria (corregida)
│   └── DBVehicleRepository.cs     ← stub para implementación futura de BD
└── Infraestructure/
    └── Singleton/
        └── MemoryCollection.cs    ← Singleton Pattern
```

### 3.2 Diagrama de arquitectura general

```mermaid
classDiagram
    class HomeController {
        -IVehicleRepository _vehicleRepository
        +Index() IActionResult
        +AddMustang() IActionResult
        +AddExplorer() IActionResult
        +AddEscape() IActionResult
        +StartEngine(string id) IActionResult
        +StopEngine(string id) IActionResult
        +AddGas(string id) IActionResult
    }

    class IVehicleFactory {
        <<interface>>
        +CreateVehicle() Vehicle
    }

    class IVehicleRepository {
        <<interface>>
        +GetVehicles() ICollection~Vehicle~
        +AddVehicle(Vehicle)
        +Find(string) Vehicle
    }

    class MyVehiclesRepository {
        -MemoryCollection _memoryCollection
    }

    class MemoryCollection {
        -static MemoryCollection _instance
        +ICollection~Vehicle~ Vehicles
        +static MemoryCollection Instance
    }

    class CarBuilder {
        -string color
        -string brand
        -string model
        -int year
        +Build() Vehicle
    }

    HomeController --> IVehicleFactory : crea vehículos vía
    HomeController --> IVehicleRepository : persiste vehículos vía
    IVehicleRepository <|.. MyVehiclesRepository
    MyVehiclesRepository --> MemoryCollection : Singleton
    IVehicleFactory <|.. MustangFactory
    IVehicleFactory <|.. ExplorerFactory
    IVehicleFactory <|.. EscapeFactory
    MustangFactory ..> CarBuilder
    ExplorerFactory ..> CarBuilder
    EscapeFactory ..> CarBuilder
```

### 3.3 Justificación de principios SOLID aplicados

| Principio | Aplicación |
|-----------|-----------|
| **S** — Single Responsibility | Cada factory crea solo un tipo de vehículo. `CarBuilder` solo construye `Car`. |
| **O** — Open/Closed | Agregar un nuevo modelo = crear nueva factory. No se modifica código existente. |
| **L** — Liskov Substitution | `MyVehiclesRepository` y `DBVehicleRepository` son intercambiables via `IVehicleRepository`. |
| **I** — Interface Segregation | `IVehicleFactory` e `IVehicleRepository` tienen contratos mínimos y específicos. |
| **D** — Dependency Inversion | `HomeController` depende de `IVehicleRepository` e `IVehicleFactory` (abstracciones), no de implementaciones concretas. |

---

## 4. Guión para el video de evidencia

### Duración estimada: 5-8 minutos

**Paso 1 — Mostrar el código implementado (2 min)**
1. Abrir VS Code / Visual Studio con el proyecto
2. Mostrar `Factories/` → explicar `IVehicleFactory` y las 3 factories concretas
3. Mostrar `ModelBuilders/CarBuilder.cs` → señalar la propiedad `Year` y la corrección del bug
4. Mostrar `Infraestructure/Singleton/MemoryCollection.cs` → explicar el patrón Singleton
5. Mostrar `HomeController.cs` → señalar el uso de `IVehicleFactory` en lugar de `new Car()`

**Paso 2 — Ejecutar la aplicación (3 min)**
1. Correr `dotnet run` en la terminal (o F5 en el IDE)
2. Abrir el navegador en `https://localhost:xxxx`
3. Hacer clic en **Add Mustang** → verificar que aparece en la tabla con el año actual
4. Hacer clic en **Add Explorer** → verificar que se agrega sin perder el Mustang (prueba del Singleton)
5. Hacer clic en **Add Escape** → verificar el nuevo modelo (Factory Method)
6. Usar **Start Engine** en un vehículo → funciona (tiene gas = 0, primero usar Add Gas)
7. Usar **LLenar tanque** → agregar gas
8. Usar **Start Engine** nuevamente → motor enciende
9. Recargar la página → los vehículos siguen ahí (Singleton funciona)

**Paso 3 — Mostrar el git (1 min)**
1. Mostrar `git log --oneline` con los commits del taller
2. Mostrar el repositorio en GitHub con todos los archivos subidos

---

## 5. Código en GitHub

El código fuente con la implementación completa de los patrones de diseño está disponible en:

> **[URL de tu repositorio en GitHub]**

Rama: `master`  
Archivos clave:
- `DesignPatterns/Factories/` — Factory Method
- `DesignPatterns/ModelBuilders/CarBuilder.cs` — Builder Pattern
- `DesignPatterns/Infraestructure/Singleton/MemoryCollection.cs` — Singleton
- `DesignPatterns/Repositories/` — Repository Pattern
