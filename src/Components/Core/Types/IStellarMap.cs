namespace StellarMap.Core;

public interface IStellarMap : IEqualityComparer<IStellarMap>
{
    string Name { get; init; }
    Dictionary<string, string> MetaData { get; }

    // I had to switch from Identifier to strings for the Dictionary key so it works easier with System.Text.Json serialization

    Result Add<T>(T t) where T : IStellarObject;

    Result<T> Get<T>(Identifier identifier) where T : IStellarObject;

    Result<int> GetObjectCount(StellarObjectType type);
}
