using System.Collections.ObjectModel;
using System.Windows.Input;
using Forge.Core.Domain;
using Forge.Desktop.Infrastructure;

namespace Forge.Desktop.ViewModels;

public sealed class NavItem(string key, string title, Func<object>? factory, string? disabledReason = null)
{
    public string Key { get; } = key;
    public string Title { get; } = title;
    public Func<object>? Factory { get; } = factory;
    public bool IsEnabled => Factory is not null;
    public string? DisabledReason { get; } = disabledReason;
    public string ToolTip => DisabledReason ?? Title;
}

public sealed class MainViewModel : ObservableObject
{
    public AppServices S => AppServices.Instance;
    public ObservableCollection<NavItem> Nav { get; }
    private readonly Dictionary<string, object> _pages = new();

    private object? _page;
    public object? CurrentPage { get => _page; set => Set(ref _page, value); }
    private string _currentKey = "";
    public string CurrentKey { get => _currentKey; set => Set(ref _currentKey, value); }

    public ICommand NavigateCommand { get; }
    public ICommand CancelCommand { get; }

    public MainViewModel()
    {
        Nav = new ObservableCollection<NavItem>
        {
            new("dashboard", Loc.T("Kontrol Merkezi", "Control Center"), () => new DashboardViewModel(this)),
            new("new", Loc.T("Yeni Oyun Oluştur", "Create New Game"), () => new NewGameViewModel(this)),
            new("projects", Loc.T("Oyun Projelerim", "My Game Projects"), () => new ProjectsViewModel(this)),
            new("engines", Loc.T("Unreal Engine Yönetimi", "Unreal Engine Management"), () => new EnginesViewModel()),
            new("import", Loc.T("Dosya Aktarma", "File Import"), () => new ImportViewModel()),
            new("library", Loc.T("Varlık Kütüphanesi", "Asset Library"), () => new LibraryViewModel(false)),
            new("characters", Loc.T("Karakterler", "Characters"), () => new LibraryViewModel(true)),
            new("maps", Loc.T("Haritalar", "Maps"), () => new MapsViewModel()),
            new("systems", Loc.T("Oyun Sistemleri", "Game Systems"), () => new SystemsViewModel()),
            new("blueprint", Loc.T("Blueprint Araçları", "Blueprint Tools"), null,
                Loc.T("Bu sürümde yok: Blueprint/Data Asset/Input Mapping üretimi henüz uygulanmadı. Blueprint derleme denetimi Test Merkezi'nde.", "Not in this version. Blueprint compile check is in the Test Center.")),
            new("cpp", Loc.T("C++ Modülleri", "C++ Modules"), () => new CppViewModel()),
            new("build", Loc.T("Derleme Merkezi", "Build Center"), () => new BuildViewModel()),
            new("tests", Loc.T("Test Merkezi", "Test Center"), () => new HealthViewModel()),
            new("github", "GitHub", () => new GitViewModel()),
            new("backups", Loc.T("Yedekler", "Backups"), () => new BackupsViewModel()),
            new("logs", Loc.T("İşlem Geçmişi", "Operation History"), () => new LogsViewModel()),
            new("settings", Loc.T("Ayarlar", "Settings"), () => new SettingsViewModel()),
        };
        NavigateCommand = new RelayCommand(p => Navigate(p as string ?? "dashboard"));
        CancelCommand = new RelayCommand(_ => S.Cancel(), _ => S.IsBusy);
        Navigate("dashboard");
    }

    public void Navigate(string key, bool refresh = false)
    {
        var item = Nav.FirstOrDefault(n => n.Key == key);
        if (item?.Factory is null) return;
        if (refresh || !_pages.TryGetValue(key, out var page))
        {
            page = item.Factory();
            _pages[key] = page;
        }
        if (page is IPage p) p.OnShown();
        CurrentKey = key;
        CurrentPage = page;
    }
}

/// <summary>Sayfa gösterildiğinde (ör. seçili proje değiştiyse) yenilenmek için.</summary>
public interface IPage
{
    void OnShown();
}
