using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace InteraccionApi_JSON_Placeholder
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Hacer la petición GET y deserializar el JSON -------------------------------------------------------

            HttpClient client = new HttpClient(); //HttpClient, es una clase de .NET que se usa para hacer peticiones HTTP como GET, POST, PUT, etc.
            client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");

            var response = await client.GetAsync("/posts");
            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            try
            {
                List<Post> posts = JsonSerializer.Deserialize<List<Post>>(json, options);

                //List<Post> posts = await client.GetFromJsonAsync<List<Post>>("/posts");
                /*
                  Este método GetFromJsonAsync<T>() hace dos cosas:
                  1. Realiza una petición GET al endpoint https://jsonplaceholder.typicode.com/posts
                  2. Deserializa automáticamente el JSON que recibe y lo convierte en objetos del tipo T que
                  tú especifiques. En este caso, convierte el JSON en una List<Post>.
                  3.Guarda esa lista en la variable posts   */

            //Mostrar los títulos de los primeros 10 posts -------------------------------------------------------
            Console.WriteLine("Titulos de los primeros 10 Posts:");

                for (int i = 0; i < 10 && i < posts.Count; i++)
                {
                    Console.WriteLine($"Post Nº{i + 1}. Id: {posts[i].Id}");
                    Console.WriteLine($"Title: {posts[i].Title},\nBody: {posts[i].Body}\n");
                }

            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Error al obtener los posts: {ex.Message}");
            }


        }
                
        public class Post
        {
            private int userId;

            private int id;

            private string title;

            private string body;

            public int UserId { get => userId; set => userId = value; }
            public int Id { get => id; set => id = value; }
            public string Title { get => title; set => title = value; }
            public string Body { get => body; set => body = value; }
        }
    }
}
