# Mantequilla y Vainilla – Gestión de tienda

Aplicación de escritorio WPF (C#) con base de datos SQLite para gestionar el catálogo de una pastelería artesanal: **categorías** y **productos**.

**Autora:** Karol Serrano Martín

---

## 1. Tema del proyecto

*Mantequilla y Vainilla* es una pastelería y repostería artesanal. La aplicación permite al dueño del negocio:

- Gestionar las **categorías** del catálogo (Tartas, Galletas, Bollería, Chocolates…).
- Gestionar los **productos** de cada categoría (precio, stock, disponibilidad).
- **Buscar** categorías y productos por nombre.
- **Filtrar** los productos por categoría.

## 2. Base de datos

Archivo: `tienda.db` (SQLite), incluido en la carpeta del proyecto.

### Tablas

**Categorias**

| Campo | Tipo | Notas |
|---|---|---|
| Id | INTEGER | Clave primaria, autoincremental |
| Nombre | TEXT | Obligatorio y único |
| Descripcion | TEXT | Opcional |

**Productos**

| Campo | Tipo | Notas |
|---|---|---|
| Id | INTEGER | Clave primaria, autoincremental |
| Nombre | TEXT | Obligatorio |
| Descripcion | TEXT | Opcional |
| Precio | REAL | Obligatorio, mayor o igual que 0 |
| Stock | INTEGER | Obligatorio, mayor o igual que 0 |
| Disponible | INTEGER | 1 = disponible, 0 = no disponible |
| CategoriaId | INTEGER | Clave foránea hacia Categorias(Id) |

### Relación

Relación **1:N**: una categoría tiene muchos productos y cada producto pertenece a una sola categoría.

```
Categorias (1) ────────< Productos (N)
```

- `ON UPDATE CASCADE`: si cambia el Id de una categoría, se actualizan sus productos.
- `ON DELETE RESTRICT`: no se puede eliminar una categoría que tenga productos asociados.

## 3. Estructura del proyecto

```
Data/          Database.cs  → acceso a SQLite (consultas y CRUD)
Models/        Category.cs, Product.cs
Resources/     fonts/ (tipografía) e image/ (logo e iconos)
MainWindow     Ventana principal (XAML + código)
App.xaml       Estilos y colores globales
tienda.db      Base de datos SQLite
```

## 4. Capturas de pantalla

> Sustituye estas rutas por tus capturas (por ejemplo, en una carpeta `Capturas/`).

**Ventana principal**

![Ventana principal](Capturas/principal.png)

**Alta de un producto (CRUD – Crear)**

![Crear producto](Capturas/crear.png)

**Edición de un producto (CRUD – Actualizar)**

![Editar producto](Capturas/editar.png)

**Eliminación (CRUD – Borrar)**

![Eliminar producto](Capturas/eliminar.png)

**Filtro por categoría y búsqueda**

![Filtro](Capturas/filtro.png)

## 5. Decisión estética

La estética evoca una pastelería artesanal: tonos cálidos y suaves, como los de la repostería.

**Paleta de colores**

| Color | Hex | Uso |
|---|---|---|
| Crema | `#FAF3E8` | Fondo de la ventana |
| Vainilla | `#FFFDF9` | Paneles y cabecera |
| Canela | `#8C583A` | Títulos y textos destacados |
| Caramelo | `#D49A6A` | Detalles |
| Chocolate | `#3B2820` | Texto principal |
| Salvia | `#5A8F69` | Botón Guardar |
| Frambuesa | `#C85A53` | Acento |
| Rosa pálido | `#F4DAD7` | Botones de eliminar |

**Tipografía:** *Shantell Sans*, una fuente de aspecto manuscrito y cercano, incluida en `Resources/fonts`.

**Iconos:** imágenes PNG propias en `Resources/image` (categoría, producto, añadir, editar, eliminar, guardar, limpiar y formulario), para identificar cada acción de un vistazo.

**Diseño:** ventana dividida en tres paneles: categorías (izquierda), productos con búsqueda y filtro (centro) y formulario de producto (derecha). Los botones de borrado van en rosa para distinguirlos de las demás acciones.

## 6. Notas para ejecutar el proyecto

- Abrir `Proyecto_Final_UD2_KarolSerranoMartín.slnx` con una versión reciente de Visual Studio 2022 o posterior (el formato `.slnx` no se abre en versiones antiguas). Si hay problemas, también se puede abrir directamente el archivo `.csproj`.
- Versión de .NET: **[indica aquí la tuya, por ejemplo .NET 8]**, con la carga de trabajo *Desarrollo de escritorio con .NET* instalada.
- El paquete NuGet `Microsoft.Data.Sqlite` se restaura automáticamente al compilar (hace falta conexión a internet la primera vez).
- `tienda.db` está en la carpeta del proyecto con *Copy to Output Directory = Copy if newer*, así que se copia sola junto al ejecutable. La aplicación la abre desde la carpeta de ejecución.
- Si la base de datos faltara, la aplicación crea las tablas y unos datos de ejemplo al arrancar.
- No se puede eliminar una categoría que tenga productos; hay que eliminar o mover antes sus productos.
