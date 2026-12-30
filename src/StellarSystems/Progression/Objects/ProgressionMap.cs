using System.Xml.Linq;

namespace StellarMap.Progression;

public class ProgressionMap : StellarMap.Core.StellarMap, IProgressionMap
{
    [JsonPropertyOrder(1)]
    public string Name { get; init; }

    [JsonPropertyOrder(2)]
    public Dictionary<string, string> MetaData { get; init; }

    [JsonPropertyOrder(3)]
    public Dictionary<string, ProgressionStarSystem>? StarSystems { get; set; }

    [JsonPropertyOrder(4)]
    public Dictionary<string, ProgressionStar>? Stars { get; set; }

    [JsonPropertyOrder(5)]
    public Dictionary<string, ProgressionPlanet>? Planets { get; set; }

    [JsonPropertyOrder(6)]
    public Dictionary<string, ProgressionSatelite>? Satelites { get; set; }

    [JsonPropertyOrder(7)]
    public Dictionary<string, ProgressionAsteroid>? Asteroids { get; set; }

    [JsonPropertyOrder(8)]
    public Dictionary<string, Comet>? Comets { get; set; }

    [JsonPropertyOrder(9)]
    public Dictionary<string, Habitat>? Habitats { get; set; }


    #region Constructors
    public ProgressionMap() { }

    public ProgressionMap(string name)
    {
        Name = name;
        MetaData = new();
    }
    #endregion

    public virtual void DefaultMetaData()
    {
        MetaData.Add("Map", "ProgressionMap");
        MetaData.Add("Version", "0.2");
        MetaData.Add("Author", "ErogicMage");
        MetaData.Add("Email", "ErgodicMage@gmail.com");
        MetaData.Add("License", "MIT License, 2027");
        MetaData.Add("Github", "https://github.com/ErgodicMage/StellarMap2");
        MetaData.Add("Date", DateOnly.FromDateTime(DateTime.Now).ToString());
    }

    #region Get
    public Result<ProgressionStarSystem> GetProgressionStarSystem(Identifier identifier)
        => Get<StarSystem>(identifier).Convert<ProgressionStarSystem, StarSystem>();

    public Result<ProgressionStar> GetProgressionStar(Identifier identifier)
        => Get<Star>(identifier).Convert<ProgressionStar, Star>();

    public Result<ProgressionPlanet> GetProgressionPlanet(Identifier identifier)
        => Get<Planet>(identifier).Convert<ProgressionPlanet, Planet>();

    public Result<ProgressionSatelite> GetProgressionSatelite(Identifier identifier)
        => Get<Satelite>(identifier).Convert<ProgressionSatelite, Satelite>();

    public Result<ProgressionAsteroid> GetProgressionAsteroid(Identifier identifier)
        => Get<Asteroid>(identifier).Convert<ProgressionAsteroid, Asteroid>();

    public Result<Habitat> GetHabitat(Identifier identifier)
        => Get<Habitat>(identifier);
    #endregion

    #region Add
    public Result Add(ProgressionStarSystem starSystem) => Add<StarSystem>(starSystem);

    public Result Add(ProgressionStar star) => Add<Star>(star);

    public Result Add(ProgressionPlanet planet) => Add<Planet>(planet);

    public Result Add(ProgressionSatelite satelite) => Add<Satelite>(satelite);

    public Result Add(ProgressionAsteroid asteroid) => Add<Asteroid>(asteroid);
    #endregion

    #region Dictionary
    protected override void CreateDictionary<T>()
    {
        var foundObjectType = ProgressionObjectType.FromName(typeof(T).Name);
        if (!foundObjectType.Success) return;

        // can not use switch pattern matching expressions because
        // StarSystems ??= new returns a different type than Stars ?? = new() so it doesn't know what to "return"
        switch (foundObjectType.Value.Name)
        {
            case ProgressionObjectType.PROGRESSIONSTARSYSTEM: StarSystems ??= new(); break;
            case ProgressionObjectType.PROGRESSIONSTAR: Stars ??= new(); break;
            case ProgressionObjectType.PROGRESSIONPLANET: Planets ??= new(); break;
            case ProgressionObjectType.PROGRESSIONSATELITE: Satelites ??= new(); break;
            case ProgressionObjectType.PROGRESSIONASTEROID: Asteroids ??= new(); break;
            case ProgressionObjectType.COMET: Comets ??= new(); break;
            case ProgressionObjectType.HABITAT: Habitats ??= new(); break;
        }
    }

    protected override Result<Dictionary<string, T>> GetDictionary<T>()
    {
        var foundObjectType = ProgressionObjectType.FromName(typeof(T).Name);
        if (!foundObjectType.Success)
            return Result.Error(foundObjectType.ErrorMessage);

        return foundObjectType.Value.Name switch
        {
            ProgressionObjectType.PROGRESSIONSTARSYSTEM => (StarSystems as Dictionary<string, T>)!,
            ProgressionObjectType.PROGRESSIONSTAR => (Stars as Dictionary<string, T>)!,
            ProgressionObjectType.PROGRESSIONPLANET => (Planets as Dictionary<string, T>)!,
            ProgressionObjectType.PROGRESSIONSATELITE => (Satelites as Dictionary<string, T>)!,
            ProgressionObjectType.PROGRESSIONASTEROID => (Asteroids as Dictionary<string, T>)!,
            ProgressionObjectType.COMET => (Comets as Dictionary<string, T>)!,
            ProgressionObjectType.HABITAT => (Habitats as Dictionary<string, T>)!,
            _ => Result.Error($"{foundObjectType.Value.Name} is not in a StallarMap")
        };
    }

    #endregion

    #region GenObjectCount
    public override Result<int> GetObjectCount(StellarObjectType type)
    {
        return type.Name switch
        {
            ProgressionObjectType.PROGRESSIONSTARSYSTEM => StarSystems is null ? 0 : StarSystems.Count,
            ProgressionObjectType.PROGRESSIONSTAR => Stars is null ? 0 : Stars.Count,
            ProgressionObjectType.PROGRESSIONPLANET => Planets is null ? 0 : Planets.Count,
            ProgressionObjectType.PROGRESSIONSATELITE => Satelites is null ? 0 : Satelites.Count,
            ProgressionObjectType.PROGRESSIONASTEROID => Asteroids is null ? 0 : Asteroids.Count,
            ProgressionObjectType.COMET => Comets is null ? 0 : Comets.Count,
            ProgressionObjectType.HABITAT => Habitats is null ? 0 : Habitats.Count,
            _ => -50001
        };
    }
    #endregion
}
