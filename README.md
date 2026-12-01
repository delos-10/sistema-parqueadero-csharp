# Sistema de Gestión de Parqueadero

Aplicación de escritorio desarrollada en **C# / Windows Forms (.NET 10)** con arquitectura en capas y persistencia en **SQLite** mediante **Entity Framework Core**. Permite administrar el registro de vehículos, controlar ingresos y salidas con cálculo de tarifa y consultar reportes en tiempo real con **LINQ**.

## Caso elegido

**Parqueadero** (`Vehiculo` → `Ingreso`).

## Integrantes y roles

| Integrante | Rol | Responsabilidad principal |
| --- | --- | --- |
| **Juan De Los Rios** | Líder técnico, ventanas principales y documentación | Repositorio, solución en capas, paquetes NuGet, `DbContext`, referencias, menú principal y `README.md` |
| **Sebastián** | Modelos y datos | Entidades (`Vehiculo`, `Ingreso`), encapsulamiento con validaciones, relación `1:N`, interfaz y repositorios |
| **Kleider** | Servicios y reportes | Reglas de negocio, validaciones de operación, cálculo de tarifas y reportes con LINQ |

*(Cada integrante es dueño de sus archivos y de al menos un formulario para garantizar commits independientes y evitar conflictos en Git).*

## Funcionalidades y formularios

* **Menú principal (`FormPrincipal`):** Ventana de inicio con acceso a los módulos de vehículos, ingresos y reportes.
* **Gestión de vehículos (`FormVehiculos`):** Registrar, buscar en vivo, editar y eliminar vehículos (placa, tipo y propietario) con validaciones mediante `ErrorProvider`.
* **Control de ingresos y salidas (`FormIngresos`):** Seleccionar un vehículo registrado desde un `ComboBox`, registrar la entrada con fecha/hora actual, marcar la salida y calcular automáticamente el valor a pagar sin que la aplicación se cierre por datos inválidos.
* **Reportes (`FormReportes`):** Consultas con **LINQ** visibles en grilla y etiquetas de resumen:
  1. **Vehículos en el parqueadero:** listado y conteo de ingresos activos (sin fecha de salida).
  2. **Resumen de recaudo por tipo de vehículo:** cantidad de ingresos finalizados y total recaudado agrupado por tipo (carro / moto).

## Reparto de archivos por capa

| Capa (Proyecto) | Archivos asignados | Responsable |
| --- | --- | --- |
| `Parqueadero.Modelos` | `Vehiculo.cs`, `Ingreso.cs` | Sebastián |
| `Parqueadero.Datos` | `ParqueaderoContext.cs` | Juan De Los Rios |
| `Parqueadero.Datos` | `IRepositorio.cs`, `VehiculoRepositorio.cs`, `IngresoRepositorio.cs` | Sebastián |
| `Parqueadero.Servicios` | `VehiculoServicio.cs`, `IngresoServicio.cs`, `ReporteServicio.cs` | Kleider |
| `Parqueadero.Escritorio` | `FormPrincipal.cs`, `Program.cs` | Juan De Los Rios |
| `Parqueadero.Escritorio` | `FormVehiculos.cs` | Sebastián |
| `Parqueadero.Escritorio` | `FormIngresos.cs`, `FormReportes.cs` | Kleider |

## Modelo de base de datos (SQLite)

Un **Vehículo** puede registrar muchos **Ingresos** (relación uno a muchos `1:N`). En el formulario de ingresos, el vehículo se selecciona mediante un `ComboBox` enlazado a `VehiculoId`.

```mermaid
erDiagram
    VEHICULO ||--o{ INGRESO : registra
    VEHICULO {
        int Id PK
        string Placa
        string Tipo
        string Propietario
    }
    INGRESO {
        int Id PK
        datetime FechaEntrada
        datetime FechaSalida
        int TarifaHora
        int VehiculoId FK
    }
```

## Cómo ejecutar el proyecto

1. Clonar el repositorio desde Visual Studio.
2. Restaurar los paquetes NuGet (`Microsoft.EntityFrameworkCore.Sqlite` versión estable `10.x`).
3. Establecer `Parqueadero.Escritorio` como proyecto de inicio.
4. Ejecutar con `F5` (la base de datos `parqueadero.db` se crea automáticamente con `EnsureCreated()`).


*(La base de datos se crea automáticamente con datos de ejemplo listos para probar).*

## Captura de la aplicación

<img width="1600" height="1251" alt="image" src="https://github.com/user-attachments/assets/f495a91e-3792-41cb-90a1-5bcbbb31a12e" />

