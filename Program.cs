using System.Text.Json;

    string ruta = "productos1.json";
if (File.Exists(ruta))
{
    Console.WriteLine("a");
}

Console.WriteLine(Path.GetFullPath(ruta));
Console.WriteLine(Path.GetFullPath("productos1.json"));
//string json = File.ReadAllText("productos1.json");

// serializacion
// de forma sincronica osea espera a que termine de leer para seguir
// string json = File.ReadAllText ("producto1.json");
// producto producto = JsonSerializer.Deserialize<producto>(json);


//leer de forma sincronica

string json = await File.ReadAllTextAsync("productos1.json");
List<Producto>? producto = JsonSerializer.Deserialize<List<Producto>>(json);


//for (int i = 0; i < producto.Count; i++)


//3 modificar los datos




try
{
    int valorTotalStock = producto.stock  ;
    if (valorTotalStock<3)
    {
        producto.NecesitaRepo=true;

    }else
    {
        producto.NecesitaRepo=false;
    }
}
catch (Exception)
{
    
    throw;
}*/




