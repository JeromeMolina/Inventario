# Sistema de Inventario Móvil

Aplicación móvil de gestión de inventario desarrollada con **.NET MAUI y C#**, que permite administrar productos y categorías mediante una base de datos local SQLite.

El proyecto forma parte de la asignatura de **Computación Móvil** y tiene como objetivo aplicar los conceptos de desarrollo multiplataforma, persistencia de datos y construcción de interfaces móviles.

## Características principales

- **Gestión de productos:** administración de los registros de productos del inventario.
- **Gestión de categorías:** organización de los productos mediante categorías.
- **Base de datos local:** almacenamiento persistente de información mediante SQLite.
- **Interfaz multiplataforma:** desarrollo de interfaces utilizando XAML y .NET MAUI.
- **Persistencia de datos:** separación de las operaciones de acceso a datos y las interfaces de usuario.

## Tecnologías utilizadas

| Tecnología | Descripción |
|---|---|
| C# | Lenguaje de programación principal. |
| .NET MAUI | Framework para desarrollo de aplicaciones multiplataforma. |
| XAML | Diseño de interfaces de usuario. |
| SQLite | Base de datos local. |
| Visual Studio Code | Entorno de desarrollo. |
| Git y GitHub | Control de versiones y alojamiento del código fuente. |

## 📂 Estructura del proyecto

```text
MauiAppCITILSqlite001/
│
├── Entidades/
│   ├── Categoria.cs
│   └── Producto.cs
│
├── Persistencia/
│   ├── BaseDatos.cs
│   ├── Categorias.cs
│   └── Productos.cs
│
├── Platforms/
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
│
├── Resources/
│   ├── AppIcon/
│   ├── Fonts/
│   ├── Images/
│   ├── Splash/
│   └── Styles/
│
├── Utilidades/
│   └── Lectura.cs
│
├── App.xaml
├── App.xaml.cs
├── MauiProgram.cs
├── CategoriasPage.xaml
├── CategoriasPage.xaml.cs
├── ProductosPage.xaml
├── ProductosPage.xaml.cs
└── MauiAppCITILSqlite001.csproj
```

## ⚙️ Requisitos previos

Para ejecutar y trabajar con el proyecto se requiere:

- Windows 10 o superior.
- .NET SDK compatible con el proyecto.
- .NET MAUI Workload.
- Android SDK para compilar y ejecutar la aplicación en Android.
- Visual Studio Code.
- Extensión C# para Visual Studio Code.

## Instalación y ejecución

**1. Clonar el repositorio**

```bash
git clone https://github.com/JeromeMolina/Inventario.git
```

**2. Ingresar al directorio del proyecto**

```bash
cd Inventario
```

**3. Restaurar las dependencias**

```bash
dotnet restore
```

**4. Verificar los workloads necesarios**

```bash
dotnet workload restore
```

**5. Compilar el proyecto**

```bash
dotnet build
```

Para compilar específicamente para Android, se necesita tener configurado el Android SDK y el entorno de desarrollo correspondiente.

## Persistencia de datos

La aplicación utiliza SQLite como sistema de almacenamiento local, permitiendo conservar los datos de productos y categorías en una base de datos dentro del dispositivo.

La lógica de persistencia se encuentra organizada en la carpeta `Persistencia`, separando la configuración de la base de datos de las operaciones relacionadas con productos y categorías.

## Objetivo académico

Aplicar los conocimientos adquiridos en Computación Móvil mediante el desarrollo de una aplicación multiplataforma que integre interfaces gráficas, programación en C# y almacenamiento de información utilizando una base de datos SQLite.

## 👨‍💻 Autor

**Jerome Ismael Molina Cortez**

Estudiante de Ingeniería en Tecnologías de la Información.

GitHub: [@JeromeMolina](https://github.com/JeromeMolina)

---

Proyecto académico desarrollado con fines educativos.