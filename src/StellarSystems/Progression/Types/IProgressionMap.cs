namespace StellarMap.Progression;

public interface IProgressionMap : IStellarMap
{
    Dictionary<string, ProgressionStarSystem>? StarSystems { get; set; }
    Dictionary<string, ProgressionStar>? Stars { get; set; }
    Dictionary<string, ProgressionPlanet>? Planets { get; set; }
    Dictionary<string, ProgressionSatelite>? Satelites { get; set; }
    Dictionary<string, ProgressionAsteroid>? Asteroids { get; set; }
    //Dictionary<string, ProgressionComet>? Comets { get; set; }
    Dictionary<string, Habitat>? Habitats { get; set; }

    Result<ProgressionStarSystem> GetProgressionStarSystem(Identifier identifier);
    Result<ProgressionStar> GetProgressionStar(Identifier identifier);
    Result<ProgressionPlanet> GetProgressionPlanet(Identifier identifier);
    Result<ProgressionSatelite> GetProgressionSatelite(Identifier identifier);
    Result<ProgressionAsteroid> GetProgressionAsteroid(Identifier identifier);
}
