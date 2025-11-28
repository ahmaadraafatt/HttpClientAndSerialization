using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace CAHttpClientJson
{
    class Program
    {
        private static readonly HttpClient httpClient = new HttpClient();

        static async Task Main(string[] args)
        {
            try
            {
                var response = await httpClient.GetAsync("https://jsonplaceholder.typicode.com/todos");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Request failed. Status Code: {(int)response.StatusCode} - {response.StatusCode}");
                    return;
                }

                var todoes = await response.Content.ReadFromJsonAsync<List<Todo>>(
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                foreach (var item in todoes)
                    Console.WriteLine(item);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("Network or connection error:");
                Console.WriteLine(ex.Message);
            }
            catch (JsonException ex)
            {
                Console.WriteLine("Error while parsing JSON:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error:");
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }

    public class Todo
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public bool Completed { get; set; }

        public override string ToString()
        {
            return $"\n [{Id} - UserId: {UserId}] -  {Title} {(Completed ? "completed" : "not completed")}";
        }
    }
}
