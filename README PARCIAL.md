Proyecto Gestor de Estudiantes
Descripción
Gestor de Estudiantes es una aplicación en Windows Forms (C#) que permite:
•	Cargar y visualizar registros desde un archivo CSV.
•	Modificar los datos directamente en la grilla.
•	Guardar los cambios en el archivo.
•	Generar fichas de estudiantes en formato TXT.
•	Enviar dichas fichas por correo electrónico con validación de dominio.
•	Utilizar una DLL externa para serialización de datos.

 Requisitos
•	Visual Studio (Community o superior) con .NET Framework.
•	Cuenta de correo con acceso SMTP (ejemplo: Gmail con contraseña de aplicación).
•	Archivo estudiantes.csv en la carpeta de ejecución.
•	Librería DataSerializers.dll incluida en el proyecto para manejo de archivos.

Instalación y Ejecución
1.	Descargar o clonar el proyecto.
2.	Abrir la solución en Visual Studio.
3.	Agregar referencia a la DLL DataSerializers.
4.	Configurar credenciales SMTP usando variables de entorno en Windows PowerShell:
5.	setx SMTP_USER "tu_correo@gmail.com"
6.	setx SMTP_PASS "tu_contraseña_app"
7.	Colocar el archivo estudiantes.csv en la carpeta bin\Debug (o la de ejecución).
8.	Ejecutar la aplicación.

Uso
•	Cargar CSV: lee los datos de estudiantes y los muestra en la tabla.
•	Guardar CSV: almacena los cambios en el archivo original.
•	Búsqueda: escribir un nombre en el campo de búsqueda para calcular promedio y estado (Aprobado/Reprobado).
•	Datos seleccionados: al elegir un registro en la tabla, se muestran los detalles en los TextBox.
•	Generar ficha: crea un archivo TXT con la información del estudiante.
•	Enviar correo: adjunta la ficha y la envía al email ingresado (solo dominios permitidos: Gmail, Hotmail, Outlook).

 Consideraciones de seguridad
•	No guardar contraseñas directamente en el código.
•	Usar variables de entorno o App.config para credenciales.
•	Nunca subir información sensible a repositorios públicos.

Casos de prueba recomendados
1. Cargar un archivo `estudiantes.csv` válido y verificar que se muestre en la tabla.  
2. Modificar una nota y usar **Guardar CSV**, luego reabrir para confirmar cambios.  
3. Buscar un estudiante existente y comprobar el cálculo del promedio.  
4. Seleccionar un estudiante y generar ficha TXT.  
5. Intentar enviar correo con dominio no permitido (`@yahoo.com`) → debe rechazarlo.  
6. Enviar ficha a un correo válido (`@gmail.com`) → debe llegar correctamente.  
