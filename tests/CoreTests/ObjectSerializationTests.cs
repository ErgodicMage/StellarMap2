using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoreTests;

public class ObjectSerializationTests
{
    [Fact]
    public void EarthJsonSerialization()
    {
        PhysicalStellarMap map = new()
        {
            Name = "Earth",
        };

        var earth = Builders.BuildEarth(map);
        Assert.NotNull(earth);

        var jsonOptions = new JsonSerializerOptions()
        {
            WriteIndented = true
        };
        
        var json = JsonSerializer.Serialize<Planet>(earth, jsonOptions);
        Assert.False(string.IsNullOrEmpty(json));
    }

    [Fact]
    public void EarthJsonSerializationDeserialization()
    {
        PhysicalStellarMap map = new()
        {
            Name = "Earth",
        };

        var earth = Builders.BuildEarth(map);
        Assert.NotNull(earth);

        var jsonOptions = new JsonSerializerOptions()
        {
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize<Planet>(earth, jsonOptions);
        Assert.False(string.IsNullOrEmpty(json));

        var newEarth = JsonSerializer.Deserialize<Planet>(json, jsonOptions);
        Assert.NotNull(newEarth);
        //Assert.Equal(Earth, newEarth);
    }

    [Fact]
    public void MapSerialization()
    {
        PhysicalStellarMap map = new("Solar System");
        map.DefaultMetaData();

        var sol = Builders.BuildSol(map);
        Assert.NotNull(sol);
        var jsonOptions = new JsonSerializerOptions()
        {
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize<IStellarMap>(map, jsonOptions);
        Assert.False(string.IsNullOrEmpty(json));

        var newMap = JsonSerializer.Deserialize<PhysicalStellarMap>(json, jsonOptions);
        Assert.NotNull(newMap);
    }
}