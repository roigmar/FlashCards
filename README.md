# Desktop App - Inglés

## Descripción

Esta es una aplicación de escritorio personalizada diseñada para profesores de inglés. Permite gestionar categorías semánticas y palabras o frases dentro de ellas mediante operaciones CRUD (Crear, Leer, Actualizar, Eliminar). Además, ofrece la funcionalidad de generar visualizaciones aleatorias y no repetitivas de las palabras una vez seleccionada una categoría, facilitando ejercicios de aprendizaje.

La aplicación está desarrollada en C# utilizando Windows Forms y .NET 8.0.

## Características

- **Gestión de Categorías Semánticas**: Crear, editar, eliminar y listar categorías temáticas.
- **Gestión de Palabras/Frases**: Dentro de cada categoría, agregar, editar, eliminar y listar palabras o frases.
- **Visualización Aleatoria**: Seleccionar una categoría y generar una secuencia aleatoria de palabras/frases sin repeticiones, ideal para ejercicios de vocabulario.
- **Interfaz de Usuario**: Interfaz intuitiva basada en Windows Forms para una experiencia de usuario fluida.

## Requisitos del Sistema

- **Sistema Operativo**: Windows 10 o superior.
- **Framework**: .NET 8.0 o superior.
- **Herramientas de Desarrollo**: Visual Studio 2022 (recomendado) o .NET CLI para compilar y ejecutar.


2. **Abrir en Visual Studio**:
   - Abre Visual Studio.
   - Selecciona "Abrir un proyecto o solución".
   - Navega hasta el archivo `FlashCards.sln` y ábrelo.

3. **Compilar y Ejecutar**:
   - En Visual Studio, selecciona la configuración de compilación (Debug o Release).
   - Presiona F5 para compilar y ejecutar la aplicación.

Alternativamente, usando .NET CLI:
```
dotnet build
dotnet run
```

## Uso

1. **Pantalla Principal**: Al iniciar la aplicación, se muestra la pantalla principal con opciones para gestionar categorías y palabras.
2. **Gestionar Categorías**: Usa los controles para crear, editar o eliminar categorías semánticas.
3. **Agregar Palabras/Frases**: Selecciona una categoría y agrega palabras o frases asociadas.
4. **Ejercicio**: Selecciona una categoría y genera una visualización aleatoria de palabras para practicar.

La aplicación guarda los datos en archivos JSON (como `colecciones.json`) para persistencia.

## Estructura del Proyecto

- `Program.cs`: Punto de entrada de la aplicación.
- `Clases/`: Contiene las clases de modelo (Alumno.cs, Coleccion.cs, etc.).
- `Forms/`: Formularios de Windows Forms (PantallaPrincipal.cs, AgregarPalabras.cs, etc.).
- `Properties/`: Recursos y configuraciones.



## Licencia

Este proyecto está bajo la Licencia MIT. Consulta el archivo `LICENSE` para más detalles.

## Contacto

Para preguntas o soporte, contacta al desarrollador.