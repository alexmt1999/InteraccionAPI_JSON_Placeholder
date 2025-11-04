# 🧾 Interacción con API JSONPlaceholder (Aplicación de Consola en C#)

Este proyecto es una aplicación de consola desarrollada en C# que realiza una petición HTTP `GET` a la API pública [JSONPlaceholder](https://jsonplaceholder.typicode.com) para obtener una lista de publicaciones (`posts`). Los datos recibidos en formato JSON se deserializan y se muestran en consola los títulos y cuerpos de los primeros 10 posts.



## 🚀 Características

- Conexión a una API externa usando `HttpClient`
- Deserialización de JSON con `System.Text.Json`
- Visualización de datos en consola
- Manejo de errores en tiempo de ejecución



## 🛠️ Tecnologías utilizadas

- [.NET 6.0+](https://dotnet.microsoft.com/)
- `HttpClient` para peticiones HTTP
- `System.Text.Json` para deserialización
- API pública: [JSONPlaceholder](https://jsonplaceholder.typicode.com)



## 📦 Estructura del proyecto

  plaintext
InteraccionApi_JSON_Placeholder
│
├── Program.cs         # Lógica principal de la aplicación
└── Post.cs            # Clase modelo para mapear los datos JSON



## 📄 Ejecución

1. Clona el repositorio o copia el código fuente.

2. Abre el proyecto en Visual Studio o VS Code.

3. Ejecuta el proyecto con: dotnet run



## 📋 Ejemplo de salida

Titulos de los primeros 10 Posts:

Post Nº1. Id: 1

Title: sunt aut facere repellat provident occaecati excepturi optio reprehenderit

Body: quia et suscipit…



## ⚠️ Notas técnicas

Se utiliza JsonSerializerOptions con PropertyNameCaseInsensitive = true para mapear correctamente las propiedades del JSON a las propiedades PascalCase de la clase Post.

También se incluye una alternativa comentada usando GetFromJsonAsync<T>() para simplificar la deserialización.



## 👨‍💻 Autor

Desarrollado por alexmt1999.



