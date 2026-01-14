# GestorDeContactos — C# Console App

Aplicación de consola desarrollada en C# para gestionar una agenda de contactos, enfocada en **validaciones**, **reglas de negocio** y **búsqueda eficiente**.  
Proyecto pensado para practicar fundamentos de C#, LINQ y diseño limpio orientado a lógica de negocio.

## Tecnologías
- C# (.NET)
- Aplicación de Consola
- LINQ

## Funcionalidades
- Crear contactos con validaciones
- Email único (no se permiten duplicados)
- Listar contactos
- Buscar contactos por:
  - Nombre
  - Email
  - Teléfono
  - Etiqueta
- Filtrar contactos por etiqueta
- Editar contactos por ID
- Eliminar contactos con confirmación
- Normalización de datos (email, textos)

## Reglas de negocio implementadas
- El **email es único** (case-insensitive y normalizado)
- No se permiten contactos sin nombre o email
- Las búsquedas no distinguen mayúsculas/minúsculas
- Las etiquetas se normalizan y agrupan correctamente

## Estructura del proyecto
- `Contacto.cs` → Modelo de dominio
- `ContactoRepository.cs` → Lógica de negocio y gestión de datos
- `Program.cs` → Interfaz de usuario por consola

Separación clara entre:
- **UI (consola)**
- **Reglas de negocio**
- **Acceso a datos en memoria**

