# Proyecto Final UD2 — Ropero

## 1. Tema elegido
Aplicación WPF para gestionar un armario personal de ropa. Permite organizar prendas por categorías (camisetas, pantalones, chaquetas...) y controlar Descripcion, Color, Temporada, Estilo.

## 2. Explicación de las tablas

### Tabla `Categorias` (principal)
| Campo | Tipo | Descripción |
|---|---|---|
| Id | INTEGER PK AUTOINCREMENT | Identificador |
| Nombre | VARCHAR(100) | Nombre de la categoría |
| Descripcion | VARCHAR(100) | Descripción opcional |
| Icono | VARCHAR(250) | Icono representativo |

### Tabla `Prendas` (secundaria, relación 1:N)
| Campo | Tipo | Descripción |
|---|---|---|
| Id | INTEGER PK AUTOINCREMENT | Identificador |
| Nombre | VARCHAR(100) | Nombre de la prenda |
| TipoPrenda | VARCHAR(100) | Superior, inferior, zapatos, Complementos |
| Color | VARCHAR(100) | Color principal |
| Temporada | VARCHAR(100) | Primavera, Verano, Otoño, ... |
| Estilo | VARCHAR(100) | Tipo de estilo si es deportiva, casual, ... |
| Descripcion | VARCHAR(100) | Descripción opcional |
| Icono | VARCHAR(250) | Icono representativo |
| CategoriaId | INTEGER FK → Categorias(Id) | Relación 1:N |

## 3. Capturas de pantalla de la aplicación

<img width="1533" height="318" alt="Listado principal" src="https://github.com/user-attachments/assets/f2e55ede-6149-4c2e-8b4c-87356d4a6bdb" />
<img width="375" height="317" alt="Listado secundario" src="https://github.com/user-attachments/assets/c3332b1d-8ee5-4573-b854-ab3d7adfe18e" />
<img width="1858" height="342" alt="Panel de edición Preda" src="https://github.com/user-attachments/assets/1e7f0e9c-0205-4933-a143-2197177423f5" />
<img width="452" height="430" alt="Panel de edición Categoria" src="https://github.com/user-attachments/assets/936424f3-9956-4d2b-a5b2-382174a754e7" />
<img width="1543" height="323" alt="5" src="https://github.com/user-attachments/assets/00c9673e-c2de-45df-91e5-51976adc92ee" />

https://github.com/user-attachments/assets/646f0fce-d46b-475c-af7a-f614541f3e13

## 4. Justificación del diseño visual
- **Colores:** fondo general suave (#F2F4F8), panel de edición diferenciado (#E8EEF9). Botones semánticos: verde para guardar, rojo para eliminar, azul para limpiar.
- **Iconos:** se usan iconos de Segoe MDL2 Assets / emojis en cabecera, listados y botones (mínimo 2 iconos exigidos).
- **Distribución Grid:** tres zonas claras (listados → detalle → acciones).
- **Tipografía:** FontSize base 14, títulos en negrita 18–20.
- **Experiencia de usuario:** tooltips en botones, MessageBox de confirmación al eliminar, validación de campos vacíos y barra de estado con el número de registros.
