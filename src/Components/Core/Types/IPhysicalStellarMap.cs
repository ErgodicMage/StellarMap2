namespace StellarMap.Core;

public interface IPhysicalStellarMap : IStellarMap
{
    Dictionary<string, StarSystem>? StarSystems { get; set; }
    Dictionary<string, Star>? Stars { get; set; }
    Dictionary<string, Planet>? Planets { get; set; }
    Dictionary<string, DwarfPlanet>? DwarfPlanets { get; set; }
    Dictionary<string, Satelite>? Satelites { get; set; }
    Dictionary<string, Asteroid>? Asteroids { get; set; }
    Dictionary<string, Comet>? Comets { get; set; }
}
