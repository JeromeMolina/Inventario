# 📦 Inventario – Maestro-Detalle con .NET MAUI + SQLite

Aplicación móvil hecha con **.NET MAUI (.NET 10)** que implementa un **Maestro-Detalle**
entre **Categorías** (maestro) y **Productos** (detalle) usando **SQLite** (`Microsoft.Data.Sqlite`) y **Dapper** como micro-ORM.

Proyecto base: el desarrollado en clase (`MauiAppCITILSqlite001`). Este repositorio contiene la versión **mejorada**.

## ✨ Mejoras respecto a la versión de clase

### Funcionalidad
| Mejora | Descripción |
|---|---|
| **Campo nuevo `Marca`** (Producto) | Se guarda, se muestra en la lista y se edita en el formulario. |
| **Campo nuevo `Icono`** (Categoría) | Emoji que identifica cada categoría, elegido con un `Picker`. |
| **Maestro-detalle en una sola pantalla** | Al elegir una categoría se cargan al instante sus productos. Ya no hace falta digitar el Id y pulsar *Consultar*. |
| **Resumen del inventario** | Total de categorías, productos y **valor del inventario** (Σ precio × stock), calculado con `LEFT JOIN` + `GROUP BY`. |
| **Búsqueda** | Filtra los productos de la categoría por nombre o marca. |
| **Alerta de stock bajo** | El stock ≤ 5 se muestra en rojo. |
| **Eliminación en cascada** | Al borrar una categoría se borran sus productos en una **transacción**, previa confirmación. |
| **Confirmación al eliminar** | Se pregunta antes de borrar categorías y productos. |
| **Validaciones** | Nombre obligatorio, categoría obligatoria, precio y stock numéricos y ≥ 0 (acepta `2.5` y `2,5`). |
| **Datos de ejemplo** | La primera vez que se abre la app se cargan categorías y productos de muestra. |
| **Refresco automático** | Al volver de la pantalla de producto, la lista y los totales se actualizan (`OnAppearing`). |

### Diseño
* Interfaz moderna con tarjetas (`Border`), encabezado con degradado y botones con estilos propios (`Resources/Styles/Tema.xaml`).
* **Tema claro y oscuro** automático (`AppThemeBinding`).
* Categorías como tarjetas horizontales con resaltado de la seleccionada (`VisualStateManager`).

### Código
* **`BaseDatos`**: una única conexión compartida; crea las tablas en el orden correcto (con `FOREIGN KEY`) y **migra** bases de datos antiguas agregando las columnas nuevas sin perder datos (`ALTER TABLE … ADD COLUMN`).
* **Inyección de dependencias** (`MauiProgram.cs`): `BaseDatos`, `Categorias` y `Productos` como *singletons*.
* Se corrigió el fallo de la versión de clase en que `SelectionChanged` podía lanzar `NullReferenceException` al limpiar la selección.
* Se eliminó la plantilla sin uso (`MainPage`, `AppShell`, `dotnet_bot.png`).

## 🗂️ Estructura
```
MauiAppCITILSqlite001/
├── Entidades/        Categoria.cs, Producto.cs
├── Persistencia/     BaseDatos.cs, Categorias.cs, Productos.cs   (CRUD con Dapper)
├── Utilidades/       Lectura.cs                                  (lectura segura de números)
├── CategoriasPage    Maestro (categorías + productos de la categoría)
├── ProductosPage     Detalle (alta / edición / baja de un producto)
└── Resources/Styles/ Tema.xaml                                   (estilos claro/oscuro)
```

## 🗄️ Modelo de datos
```
Categorias (1) ───────< (N) Productos
  Id PK                      Id PK
  Nombre                     Nombre
  Descripcion                Marca          ← nuevo
  Icono          ← nuevo     Descripcion
                             Precio
                             Stock
                             CategoriaId FK
```

## ▶️ Cómo ejecutarlo
1. Visual Studio 2026 / 2022 con la carga de trabajo **.NET Multi-platform App UI** y **.NET 10**.
2. Abrir `MauiAppCITILSqlite001.slnx` (o el `.csproj`).
3. Elegir un emulador Android (o *Windows Machine*) y ejecutar con **F5**.

Paquetes NuGet: `Dapper 2.1.100`, `Microsoft.Data.Sqlite 10.0.15`.

> Si ya había ejecutado la versión de clase en el mismo emulador, la base `inventario.db` existente se **actualiza sola**.
> Si desea empezar de cero, desinstale la app del emulador.
