using System.Text.Json;
using System.Text.Json.Serialization;

namespace Forge.Core.Domain;

public enum CameraMode { ThirdPerson, FirstPerson }
public enum PlayerMode { SinglePlayer, Multiplayer, Both }
public enum GraphicsTarget { Low, Medium, High, Epic }

/// <summary>
/// Sihirbazdan veya dışarıdan içe aktarılan JSON'dan gelen yapılandırılmış oyun tanımı.
/// Program yalnızca bu manifestte desteklenen alanları gerçekten uygular; geri kalanlar
/// <see cref="Requirements"/> listesine "yapılacak" gereksinim olarak yazılır.
/// </summary>
public sealed class GameManifest
{
    public int SchemaVersion { get; set; } = 1;
    public string DisplayName { get; set; } = "";
    public string GenreId { get; set; } = "custom";
    public string Description { get; set; } = "";
    public string Country { get; set; } = "";
    public string Region { get; set; } = "";
    public bool OpenWorld { get; set; }
    public PlayerMode Players { get; set; } = PlayerMode.SinglePlayer;
    public CameraMode Camera { get; set; } = CameraMode.ThirdPerson;
    public string MainCharacterType { get; set; } = "";
    public int CharacterCount { get; set; } = 1;
    public string MapLayout { get; set; } = "test-arena";
    public string VoiceLanguage { get; set; } = "tr";
    public List<string> SubtitleLanguages { get; set; } = new() { "tr" };
    public GraphicsTarget Graphics { get; set; } = GraphicsTarget.High;
    public string TargetPlatform { get; set; } = "Win64";
    public string EngineVersion { get; set; } = "";
    public string TemplateId { get; set; } = "third-person";
    public bool UseCpp { get; set; } = true;
    public List<string> Modules { get; set; } = new();
    public List<string> Requirements { get; set; } = new();
    public string CompanyName { get; set; } = "";
    public string ProjectVersion { get; set; } = "1.0.0";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public string ToJson() => JsonSerializer.Serialize(this, Options);

    public static GameManifest FromJson(string json)
    {
        var m = JsonSerializer.Deserialize<GameManifest>(json, Options)
                ?? throw new InvalidDataException(Loc.T("Manifest boş.", "Manifest is empty."));
        var errors = m.Validate();
        if (errors.Count > 0) throw new InvalidDataException(string.Join(Environment.NewLine, errors));
        return m;
    }

    public List<string> Validate()
    {
        var e = new List<string>();
        if (SchemaVersion != 1) e.Add(Loc.T($"Desteklenmeyen manifest şema sürümü: {SchemaVersion}", $"Unsupported manifest schema: {SchemaVersion}"));
        if (string.IsNullOrWhiteSpace(DisplayName)) e.Add(Loc.T("Oyun adı boş olamaz.", "Game name cannot be empty."));
        if (GameCatalog.FindTemplate(TemplateId) is null) e.Add(Loc.T($"Bilinmeyen şablon: {TemplateId}", $"Unknown template: {TemplateId}"));
        foreach (var mod in Modules)
            if (ModuleCatalog.Find(mod) is null) e.Add(Loc.T($"Bilinmeyen modül: {mod}", $"Unknown module: {mod}"));
        if (CharacterCount is < 0 or > 1000) e.Add(Loc.T("Karakter sayısı 0-1000 arasında olmalı.", "Character count must be 0-1000."));
        if (TargetPlatform != "Win64") e.Add(Loc.T("Şu an yalnızca Win64 hedefi destekleniyor.", "Only the Win64 target is supported right now."));
        return e;
    }
}
