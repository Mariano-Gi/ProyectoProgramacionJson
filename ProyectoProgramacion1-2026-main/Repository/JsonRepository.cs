using System.Text.Json;
using System.Text.Json.Serialization;

public class JsonRepository<T> : IRepository<T>
{
    private readonly string _rutaArchivo;
    public JsonRepository(string ruta) => _rutaArchivo = ruta;

    public List<T> LeerTodos()
    {
        if (!File.Exists(_rutaArchivo)) return new();
        var json = File.ReadAllText(_rutaArchivo);
        return JsonSerializer.Deserialize<List<T>>(json, Opciones()) ?? new();
    }

    public void GuardarTodos(List<T> items)
    {
        var json = JsonSerializer.Serialize(items, Opciones());
        File.WriteAllText(_rutaArchivo, json);
    }

    private static JsonSerializerOptions Opciones() => new()
    {
        WriteIndented = true,
        ReferenceHandler = ReferenceHandler.Preserve
    };
}