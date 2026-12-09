using System;
using System.Collections.Generic;

namespace CarrefourSearch;

class Program
{
    // Datos simulados de Carrefour (en un caso real, esto conectaría con una API o base de datos)
    // Simulated Carrefour data (in a real case, this would connect to an API or database)
    static readonly List<Contacto> _contactsDb = new()
    {
        new Contacto
        {
            Nombre = "Carrefour Market Plaza",
            Tipo = "supermercado",
            Telefono = "912345678",
            Email = "info.plaza@carrefour.es",
            Direccion = "Plaza Mayor, 12, 28012 Madrid",
            PersonaReferencia = "Maria González",
            Rol = "Gerente"
        },
        new Contacto
        {
            Nombre = "Carrefour Express Chueca",
            Tipo = "express",
            Telefono = "918765432",
            Email = "info.chueca@carrefour.es",
            Direccion = "Calle de San Andrés, 5, 28013 Madrid",
            PersonaReferencia = "Juan López",
            Rol = "Supervisor"
        },
        new Contacto
        {
            Nombre = "Carrefour Hipercor Princesa",
            Tipo = "hipercor",
            Telefono = "914567890",
            Email = "info.princesa@carrefour.es",
            Direccion = "Calle de la Princesa, 51, 28008 Madrid",
            PersonaReferencia = "Laura Martínez",
            Rol = "Directora"
        },
        new Contacto
        {
            Nombre = "Carrefour Market Gran Vía",
            Tipo = "supermercado",
            Telefono = "917654321",
            Email = "info.granvia@carrefour.es",
            Direccion = "Gran Vía, 52, 28013 Madrid",
            PersonaReferencia = "Pedro Sánchez",
            Rol = "Gerente"
        },
    };

    static void Main(string[] args)
    {
        Console.WriteLine("Carrefour Contact Data Search - .NET Version");
        Console.WriteLine(new string('=', 60));

        if (args.Length == 0)
        {
            Console.WriteLine("Uso: CarrefourSearch <consulta> [--location <ciudad>] [--persona]");
            Console.WriteLine("Prueba: CarrefourSearch \"Plaza\"");
            return;
        }

        string? query = null;
        string? location = null;
        bool searchPersona = false;

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--location" || args[i] == "-l")
            {
                location = args[++i];
            }
            else if (args[i] == "--persona" || args[i] == "-p")
            {
                searchPersona = true;
            }
            else if (!args[i].StartsWith("--"))
            {
                query = args[i];
            }
        }

        if (searchPersona)
        {
            var resultados = SearchReferencePersons(query ?? "");
            if (resultados.Count > 0)
            {
                Console.WriteLine($"\nPersonas de referencia que coinciden con '{query}':");
                Console.WriteLine(new string('=', 60));
                foreach (var r in resultados)
                {
                    Console.WriteLine($"\nTienda: {r.Nombre}");
                    Console.WriteLine($"Persona: {r.PersonaReferencia}");
                    Console.WriteLine($"Rol: {r.Rol}");
                }
            }
            else
            {
                Console.WriteLine($"\nNo se encontraron personas de referencia con '{query}'");
            }
        }
        else
        {
            var resultados = SearchContacts(query, location);
            if (resultados.Count > 0)
            {
                Console.WriteLine($"\nResultados de búsqueda para '{query}':");
                Console.WriteLine(new string('=', 60));
                foreach (var r in resultados)
                {
                    Console.WriteLine($"\nTienda: {r.Nombre}");
                    Console.WriteLine($"Tipo: {r.Tipo}");
                    Console.WriteLine($"Teléfono: {r.Telefono}");
                    Console.WriteLine($"Email: {r.Email}");
                    Console.WriteLine($"Dirección: {r.Direccion}");
                    Console.WriteLine($"Persona de referencia: {r.PersonaReferencia}");
                    Console.WriteLine($"Rol: {r.Rol}");
                }
            }
            else
            {
                Console.WriteLine($"\nNo se encontraron resultados para '{query}'");
            }
        }
    }

    static List<Contacto> SearchContacts(string query, string? location)
    {
        var resultados = new List<Contacto>();
        string queryLower = query.ToLower();

        foreach (var contacto in _contactsDb)
        {
            // Filtrar por nombre y tipo
            if (contacto.Nombre.ToLower().Contains(queryLower) ||
                contacto.Tipo.ToLower().Contains(queryLower))
            {
                if (location != null && !contacto.Direccion.ToLower().Contains(location.ToLower()))
                {
                    continue;
                }
                resultados.Add(contacto);
            }
        }

        return resultados;
    }

    static List<Contacto> SearchReferencePersons(string nombre)
    {
        var resultados = new List<Contacto>();
        string nombreLower = nombre.ToLower();

        foreach (var contacto in _contactsDb)
        {
            if (contacto.PersonaReferencia.ToLower().Contains(nombreLower))
            {
                resultados.Add(contacto);
            }
        }

        return resultados;
    }
}

public class Contacto
{
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Email { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string PersonaReferencia { get; set; } = "";
    public string Rol { get; set; } = "";
}