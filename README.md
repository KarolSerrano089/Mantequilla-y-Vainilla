# Mantequilla y Vainilla – Gestión de tienda

Aplicación de escritorio WPF (C#, .NET 10) con base de datos SQLite para gestionar el catálogo de una pastelería artesanal: **categorías** y **productos**.

**Autora:** Karol Serrano Martín

---

## 1. Tema del proyecto

*Mantequilla y Vainilla* es una pastelería y repostería artesanal. La aplicación permite al dueño del negocio:

- Gestionar las **categorías** del catálogo (Tartas, Galletas, Bollería, Chocolates…).
- Gestionar los **productos** de cada categoría (precio, stock, disponibilidad).
- **Buscar** categorías y productos por nombre.
- **Filtrar** los productos por categoría.

Las altas y ediciones se hacen en **ventanas emergentes**, y las eliminaciones piden confirmación.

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
- `ON DELETE RESTRICT`: no se puede eliminar una categoría que tenga productos asociados (la aplicación lo avisa con un mensaje).

## 3. Estructura del proyecto

```
Data/            Database.cs → acceso a SQLite (consultas y CRUD)
Models/          Category.cs, Product.cs
Resources/       fonts/ (tipografía) e image/ (logo e iconos)
MainWindow       Ventana principal: categorías, productos, búsqueda y filtro
ProductoWindow   Ventana emergente para crear y editar productos
CategoriaWindow  Ventana emergente para crear y editar categorías
App.xaml         Estilos y colores globales
tienda.db        Base de datos SQLite
```

## 4. Funcionalidades

- **CRUD de productos:** crear, editar y eliminar desde botones de la ventana principal.
- **CRUD de categorías:** crear, editar y eliminar desde el panel izquierdo.
- **Búsqueda** por nombre en categorías y en productos.
- **Filtro por categoría:** al seleccionar una categoría en la lista o en el desplegable, la tabla muestra solo sus productos.
- **Validaciones:**
  - El nombre es obligatorio.
  - El precio debe ser un número mayor o igual que 0 (se admite coma o punto).
  - El stock debe ser un entero mayor o igual que 0.
  - Todo producto necesita una categoría.
  - No se permiten categorías con nombre repetido.
- **Persistencia:** los datos se guardan en SQLite y se conservan al cerrar y volver a abrir la aplicación.

## 5. Capturas de pantalla

**Ventana principal**

![Ventana principal](Capturas/principal.png)

**Crear producto (CRUD – Crear)**

![Crear producto](Capturas/crear-producto.png)

**Editar producto (CRUD – Actualizar)**

![Editar producto](Capturas/editar-producto.png)
![Resultado de edición](Capturas/resultado-editar.png)

**Eliminar producto (CRUD – Borrar)**

![Eliminar producto](Capturas/eliminar-producto.png)
![Confirmación de borrado](Capturas/resultado-eliminar.png)

**Filtro por categoría y búsqueda**

![Filtro por categoría](Capturas/filtro.png)

**Gestión de categorías**

![Categorías](Capturas/categorias.png)

## 6. Decisión estética

La estética evoca una pastelería artesanal: tonos cálidos y suaves, como los de la repostería, y una tipografía cercana y manuscrita.

**Paleta de colores**

| Color | Hex | Uso |
|---|---|---|
| Crema | `#FAF3E8` | Fondo de la ventana |
| Vainilla | `#FFFDF9` | Paneles, cabecera y ventanas emergentes |
| Canela | `#8C583A` | Títulos y textos destacados |
| Caramelo | `#D49A6A` | Detalles |
| Chocolate | `#3B2820` | Texto principal |
| Salvia | `#5A8F69` | Botón Guardar |
| Frambuesa | `#C85A53` | Mensajes de error |
| Rosa pálido | `#F4DAD7` | Botones de eliminar y cancelar |

**Tipografía:** *Shantell Sans*, una fuente de aspecto manuscrito y amable, incluida en `Resources/fonts`.

**Iconos:** imágenes PNG propias en `Resources/image` (categoría, producto, añadir, editar, eliminar, guardar y formulario), para identificar cada acción de un vistazo.

**Diseño:** la ventana principal tiene dos paneles: categorías (izquierda) y productos con búsqueda, filtro y tabla (derecha). Para crear o editar se abre una ventana emergente centrada sobre la principal, con el mismo estilo. Los botones de borrado van en rosa para distinguirlos de las demás acciones, y el de guardar en verde salvia.

## 7. Notas para ejecutar el proyecto

- Abrir `Proyecto_Final_UD2_KarolSerranoMartín.slnx` con **Visual Studio 2026** o una versión con soporte para **.NET 10** y para el formato `.slnx`. Si hay problemas, también se puede abrir directamente el archivo `.csproj`.
- Hace falta la carga de trabajo *Desarrollo de escritorio con .NET*.
- El paquete NuGet `Microsoft.Data.Sqlite` se restaura automáticamente al compilar (se necesita conexión a internet la primera vez).
- `tienda.db` está en la carpeta del proyecto con *Copy to Output Directory = Copy if newer*, así que se copia sola junto al ejecutable y la aplicación la abre desde ahí.
- Si la base de datos faltara, la aplicación crea las tablas y unos datos de ejemplo al arrancar.
- No se puede eliminar una categoría que tenga productos; hay que eliminar o cambiar antes sus productos.
