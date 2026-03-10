# BibliotecaApp — Avalonia / C# (.NET 8)

Aplicación de gestión de biblioteca con patrón MVC, SQLite y exportación CSV.
Equivalente al enunciado de Python/Tkinter pero implementado con **Avalonia UI** para Rider.

---

## Requisitos

| Herramienta | Versión mínima |
|-------------|---------------|
| .NET SDK    | 8.0           |
| Rider       | 2023.3+       |
| NuGet (automático) | — |

---

## Estructura del proyecto

```
BibliotecaApp/
├── Program.cs                        ← Punto de entrada
├── App.axaml / App.axaml.cs         ← Configuración Avalonia + DI manual
│
├── Modelo/
│   ├── Articulo.cs                   ← Clase abstracta base
│   ├── IPrestable.cs                 ← Interfaz prestable (DiasMaximoPrestamo = 31)
│   ├── IValorable.cs                 ← Interfaz valorable
│   ├── Valoracion.cs                 ← Valoración (nota 0–10, usuario, comentario)
│   ├── Libro.cs                      ← Prestable + Valorable + ISBN-10
│   ├── Audiolibro.cs                 ← Valorable + ventana de disponibilidad
│   └── GestorBD.cs                   ← Acceso SQLite (CrearConexionBD, InicializarBD, CRUD)
│
├── Controlador/
│   └── ControladorBiblioteca.cs      ← BuscarItems, AnadirValoracion, Préstamos, CSV…
│
├── Vista/
│   ├── VentanaPrincipal.axaml/.cs    ← Ventana principal con DataGrid y filtros
│   ├── ArticuloViewModel.cs          ← ViewModel para el DataGrid
│   ├── DialogoLibro.axaml/.cs        ← Crear / editar libro
│   ├── DialogoAudiolibro.axaml/.cs   ← Crear / editar audiolibro
│   ├── DialogoValoracion.axaml/.cs   ← Añadir valoración
│   ├── DialogoVerValoraciones.axaml/.cs ← Ver valoraciones de un artículo
│   ├── VentanaConfirmacion.axaml/.cs ← Diálogo Sí/No
│   └── VentanaMensaje.axaml/.cs      ← Diálogo informativo/error
│
└── Utilidades/
    ├── ValidadorIsbn.cs              ← validar_isbn (módulo 11)
    ├── Formateador.cs                ← formatear_titulo (trim + TitleCase)
    └── CsvManejador.cs               ← Exportar / Importar CSV (CsvHelper)
```

---

## Funcionalidades implementadas

### Artículos
- **Libro**: título, año, fecha adquisición, autor, ISBN-10, prestado (bool)
- **Audiolibro**: título, año, fecha adquisición, autor, fechaInicio/Fin disponibilidad

### Validaciones
| Regla | Dónde |
|-------|-------|
| Año entre 1500 y año actual | `ControladorBiblioteca.ValidarAnio` |
| ISBN-10 (suma ponderada % 11 == 0) | `ValidadorIsbn.ValidarIsbn10` |
| Nota entre 0 y 10 | Constructor `Valoracion` |
| Título: trim + TitleCase | `Formateador.FormatearTitulo` |
| Libro disponible para préstamo | `ControladorBiblioteca.PrestarLibro` |

### CRUD completo
- Crear, editar, eliminar Libros y Audiolibros
- Préstamo / devolución de libros (solo 1 ejemplar por libro)
- Añadir valoraciones (puntuación, comentario opcional, palabras clave opcionales)
- Ver todas las valoraciones de un artículo con media calculada automáticamente

### Búsqueda
`BuscarItems` admite: ninguno, uno o varios títulos + filtros (autor, año, tipo, disponible).

### CSV
- Exportar todo el catálogo a `.csv` (diálogo de guardado)
- Importar desde `.csv`

### Base de datos SQLite
- Tabla `Articulos` (discriminador `Tipo`)
- Tabla `Valoraciones` (FK con CASCADE DELETE)
- `CrearConexionBD` y `InicializarBD` tal como especifica el enunciado

---
