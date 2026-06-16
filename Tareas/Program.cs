// Clase 9 — Archivos JSON
// Serialización/deserialización con System.Text.Json y consumo de un servicio web.
// Correr con:  dotnet run

using System.Text.Json;

/*Console.WriteLine("=== Clase 9 — Archivos JSON ===\n");

var opciones = new JsonSerializerOptions
{
    WriteIndented = true,            // salida prolija
    PropertyNameCaseInsensitive = true
};

// --- Serializar: objeto C# -> cadena JSON ---
Console.WriteLine("---- SERIALIZAR ----");
Producto papas = new Producto { Nombre = "Papas Fritas", Precio = 30 };
string jsonString = JsonSerializer.Serialize(papas, opciones);
Console.WriteLine(jsonString);

// --- Deserializar: cadena JSON -> objeto C# ---
Console.WriteLine("\n---- DESERIALIZAR ----");
string entrada = "{\"Nombre\":\"Empanadas\",\"Precio\":50}";
Producto? p = JsonSerializer.Deserialize<Producto>(entrada);
Console.WriteLine($"Nombre: {p?.Nombre}, Precio: {p?.Precio}");
*/
/* --- Consumir un servicio web con HttpClient (guardado por si no hay internet) ---
Console.WriteLine("\n---- SERVICIO WEB (HttpClient) ----");

using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
string body = await client.GetStringAsync("https://jsonplaceholder.typicode.com/todos/");
string urlApi="https://jsonplaceholder.typicode.com/todos/";


HttpResponseMessage respuesta = await HttpClient.GetAsync(urlApi);
//pedimos los datos de la APi*/

try
{
    using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
    string body = await client.GetStringAsync("https://jsonplaceholder.typicode.com/todos/");
    Tarea? tarea = JsonSerializer.Deserialize<Tarea>(body);
    Console.WriteLine($"GET ok -> Tarea #{tarea?.Id}: \"{tarea?.Title}\"  (completada: {tarea?.Completed})");
}
catch (Exception)
{
    Console.WriteLine("(sin conexión o servicio no disponible)");
}

//volvemos a convertir la clase tarea a json 

var opciones = new JsonSerializerOptions
{
    WriteIndented = true,            // salida prolija
    PropertyNameCaseInsensitive = true
};

Console.WriteLine("SERIALIZACION");
Tarea tarea1 = new Tarea {};
string jsonString = JsonSerializer.Serialize(tarea1, opciones);
Console.WriteLine(jsonString);


//IA
//volvemos a convertir la clase tarea a json pero con datos
Tarea tarea2 = new Tarea { UserID = 1, Id = 1, Title = "Hacer la cama", Completed = false };
string jsonString2 = JsonSerializer.Serialize(tarea2, opciones);                                    
Console.WriteLine(jsonString2);
//FIN DE IA 


Console.WriteLine("\n=== Fin ===");

