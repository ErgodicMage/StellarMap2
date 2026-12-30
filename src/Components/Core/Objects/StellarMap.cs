using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;

namespace StellarMap.Core;

public abstract class StellarMap : IStellarMap
{
    [JsonPropertyOrder(1)]
    public string Name { get; init; }

    [JsonPropertyOrder(2)]
    public Dictionary<string, string> MetaData { get; init; }

#pragma warning disable CS8618
    public StellarMap() { }
#pragma warning restore CS8618

    public StellarMap(string name)
    {
        Name = name;
        MetaData = new();
    }

    public Result Add<T>(T t) where T : IStellarObject
    {
        var result = GuardClause.Null(t);
        if (!result.Success) return result;
        CreateDictionary<T>();
        var dict = GetDictionary<T>();
        if (!dict.Success) return dict;

        if (dict.Value.ContainsKey(t.Identifier.Id))
            return Result.Ok(); // if it already exists then don't add it

        dict.Value.Add(t.Identifier.Id, t);
        return Result.Ok();
    }

    public Result<T> Get<T>(Identifier identifier) where T : IStellarObject
    {
        var result = GetDictionary<T>();
        if (!result.Success) return Result<T>.Error($"Can not find {identifier} in {nameof(T)}s");

        if (result.Value.TryGetValue(identifier.Id, out var value))
            return value;

        return Result.Error($"Can not find {identifier} in {nameof(T)}s");
    }

    protected abstract void CreateDictionary<T>() where T : IStellarObject;
    protected abstract Result<Dictionary<string, T>> GetDictionary<T>() where T : IStellarObject;
    public abstract Result<int> GetObjectCount(StellarObjectType type);

    public bool Equals(IStellarMap? x, IStellarMap? y) => ReferenceEquals(x, y);

    public override bool Equals(object? obj) => Equals(this, obj as IStellarMap);

    public int GetHashCode(IStellarMap obj)
        => HashCode.Combine(HashCode.Combine(Name, MetaData));

    public override int GetHashCode() => GetHashCode(this);
}
