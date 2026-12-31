using System;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

using StellarMap.Progression;
using StellarMap.ProgressionStellarBuilder;

IConfiguration config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    //.AddEnvironmentVariables()
    .Build();
var dataDir = config["DataPath"];

BuildEarthMap(dataDir!);
BuildSolMap(dataDir!);

static void BuildEarthMap(string folder)
{
    Console.WriteLine("Creating Earth");

    ProgressionMap map = new("Earth");
    map.DefaultMetaData();

    var result = BuildSolarSystem.Earth(map);
    if (!result.Success)
    {
        Console.WriteLine($"Could not Build Earth {result.ErrorMessage}");
        return;
    }

    Habitat moonBaseAlpha = HabitatBuilder.Create("Moon Base Alpha", ProgressionMapIdentifierGenerator.Instance, map)
        .WithDescription("The first base on the moon")
        .Build().Value;

    var moon = map.GetProgressionSatelite(new StellarMap.Core.Identifier("ProgressionSatelite-00001"));
    if (!moon.Success)
    {
        Console.WriteLine($"Could not find Moon {moon.ErrorMessage}");
        return;
    }
    moon.Value.AddHabitat(moonBaseAlpha);

    SaveMap(folder, "ProgressionEarth.json", map);
}

void BuildSolMap(string folder)
{
    Console.WriteLine("Creating Sol");

    ProgressionMap map = new("Sol");
    map.DefaultMetaData();

    var result = BuildSolarSystem.Sol(map);
    if (!result.Success)
    {
        Console.WriteLine($"Could not Build Earth {result.ErrorMessage}");
        return;
    }

    SaveMap(folder, "ProgressionSol.json", map);
}

static void SaveMap(string folder, string jsonFileName, ProgressionMap map)
{
    var jsonOptions = new JsonSerializerOptions()
    {
        WriteIndented = true
    };

    var json = JsonSerializer.Serialize<ProgressionMap>(map, jsonOptions);

    var fileName = Path.Combine(folder, jsonFileName);
    File.WriteAllText(fileName, json);

    Console.WriteLine($"Saved {fileName}");
}