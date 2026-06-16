// See https://aka.ms/new-console-template for more information
using System.Text.Json;

try
{
    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
    string body = await client.GetStringAsync("https://jsonplaceholder.typicode.com/users");
    Usuarios? usuario = JsonSerializer.Deserialize<Usuarios>(body);
    Console.WriteLine($"GET ok -> Tarea #{usuario?.name}: \"{usuario?.email}\"  ( {usuario?.adreess.street})");
}
catch (Exception)
{
    Console.WriteLine("(sin conexión o servicio no disponible)");
}

