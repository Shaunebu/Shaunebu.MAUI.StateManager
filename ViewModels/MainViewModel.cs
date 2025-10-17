using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shaunebu.MAUI.StateManager.Abstractions;
using Shaunebu.MAUI.StateManager.Client.Models;
using Shaunebu.MAUI.StateManager.Client.Services;
using Shaunebu.MAUI.StateManager.Enums;

namespace Shaunebu.MAUI.StateManager.Client.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IStateManager _stateManager;
    private readonly IMultiStateManager _multiStateManager;
    private readonly IUserService _userService;

    [ObservableProperty]
    private List<User> _users = new();

    [ObservableProperty]
    private string _headerTitle = "StateManager Demo";

    public IStateManager StateManager => _stateManager;

    public IStateManager ListState => _multiStateManager["UserList"];
    public IStateManager HeaderState => _multiStateManager["Header"];
    public IStateManager ActionsState => _multiStateManager["Actions"];

    public MainViewModel(IStateManager stateManager, IMultiStateManager multiStateManager, IUserService userService)
    {
        _stateManager = stateManager;
        _multiStateManager = multiStateManager;
        _userService = userService;

        InitializeStates();

        Task.Delay(1000).ContinueWith(_ =>
        {
            MainThread.BeginInvokeOnMainThread(() => LoadUsersCommand.ExecuteAsync(null));
        });
    }

    private void InitializeStates()
    {
        _stateManager.CurrentState = UIState.Loading("Iniciando aplicación...");

        ListState.CurrentState = UIState.Loading("Preparando lista...");
        HeaderState.CurrentState = UIState.Loading("Cargando...");
        ActionsState.CurrentState = UIState.Success();
    }

    [RelayCommand]
    private async Task LoadUsersAsync()
    {
        try
        {
            _stateManager.CurrentState = UIState.Loading("Cargando aplicación completa...");

            ListState.CurrentState = UIState.Loading("Obteniendo usuarios del servidor...",
                parameters: new Dictionary<string, object> { ["Operation"] = "API Call" });

            await Task.Delay(2000); 

            var users = await _userService.GetUsersAsync();
            Users = users;

            _stateManager.CurrentState = UIState.Success(data: "Aplicación cargada correctamente");

            if (users.Any())
            {
                ListState.CurrentState = UIState.Success(data: $"{users.Count} usuarios cargados");
            }
            else
            {
                ListState.CurrentState = UIState.Empty("No hay usuarios disponibles", "📭");
            }

            HeaderState.CurrentState = UIState.Success(data: $"Usuarios: {users.Count}");
        }
        catch (Exception ex)
        {
            _stateManager.CurrentState = UIState.Error($"Error general: {ex.Message}", showRetry: true);
            ListState.CurrentState = UIState.Error($"Error cargando usuarios: {ex.Message}", showRetry: true,
                onRetry: () => LoadUsersCommand.Execute(null));
        }
    }

    [RelayCommand]
    private async Task LoadEmptyUsersAsync()
    {
        try
        {
            ListState.CurrentState = UIState.Loading("Buscando usuarios...");

            await Task.Delay(1500);

            var users = await _userService.GetEmptyUsersAsync();
            Users = users;

            if (!users.Any())
            {
                ListState.CurrentState = UIState.Empty(
                    "No se encontraron usuarios",
                    "📭",
                    parameters: new Dictionary<string, object>
                    {
                        ["Suggestion"] = "Presiona 'Agregar Usuario' para comenzar",
                        ["ShowAddButton"] = true,
                        ["SearchTime"] = DateTime.Now
                    }
                );

                _stateManager.CurrentState = UIState.Custom("Búsqueda completada - Sin resultados", "🔍");
            }
            else
            {
                ListState.CurrentState = UIState.Success(data: $"{users.Count} usuarios encontrados");
            }
        }
        catch (Exception ex)
        {
            ListState.CurrentState = UIState.Error($"Error en búsqueda: {ex.Message}", showRetry: true,
                onRetry: () => LoadEmptyUsersCommand.Execute(null));
        }
    }

    [RelayCommand]
    private async Task LoadUsersWithErrorAsync()
    {
        try
        {
            _stateManager.CurrentState = UIState.Loading("Simulando operación con error...");
            ListState.CurrentState = UIState.Loading("Conectando al servidor...");

            await Task.Delay(1000); 

            var users = await _userService.GetUsersWithErrorAsync();
            Users = users;

            ListState.CurrentState = UIState.Success();
        }
        catch (Exception ex)
        {
            _stateManager.CurrentState = UIState.Error(
                "Error simulado activado",
                showRetry: true,
                onRetry: () => ShowSuccessStateCommand.Execute(null),
                parameters: new Dictionary<string, object> { ["ErrorType"] = "Simulated" }
            );

            ListState.CurrentState = UIState.Error(
                ex.Message,
                showRetry: true,
                onRetry: () => LoadUsersWithErrorCommand.Execute(null)
            );
        }
    }

    [RelayCommand]
    private void ClearUsers()
    {
        Users.Clear();

        _stateManager.CurrentState = UIState.Custom("Lista limpiada", "🧹",
            parameters: new Dictionary<string, object> { ["Action"] = "Clear" });

        ListState.CurrentState = UIState.Empty(
            "Lista vacía",
            "📝",
            data: DateTime.Now,
            parameters: new Dictionary<string, object>
            {
                ["ClearedAt"] = DateTime.Now,
                ["PreviousCount"] = 5
            }
        );

        HeaderState.CurrentState = UIState.Success(data: "Lista vacía - 0 usuarios");
    }

    [RelayCommand]
    private void ShowOfflineState()
    {
        _stateManager.CurrentState = UIState.Offline(
            "Sin conexión a internet",
            parameters: new Dictionary<string, object>
            {
                ["LastSync"] = DateTime.Now.AddMinutes(-5),
                ["RetryCount"] = 0
            }
        );

        ListState.CurrentState = UIState.Offline("Mostrando datos en caché");
    }

    [RelayCommand]
    private void ShowCustomState()
    {
        ActionsState.CurrentState = UIState.Custom(
            "¡Funcionalidad en desarrollo!",
            "🚧",
            showRetry: true,
            onRetry: () => {
                ActionsState.CurrentState = UIState.Loading("Desarrollando funcionalidad...");
                Task.Delay(2000).ContinueWith(_ =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ActionsState.CurrentState = UIState.Custom(
                            "Progreso: 75% completado",
                            "🔄",
                            parameters: new Dictionary<string, object> { ["Progress"] = 75 }
                        );
                    });
                });
            },
            parameters: new Dictionary<string, object>
            {
                ["EstimatedRelease"] = "v2.0",
                ["Progress"] = 65
            }
        );

        _stateManager.CurrentState = UIState.Custom("Estado personalizado activado", "🎛️");
    }

    [RelayCommand]
    private void ShowSuccessState()
    {
        _stateManager.CurrentState = UIState.Success(data: "Todos los sistemas funcionando");
        ListState.CurrentState = UIState.Success(data: $"Lista: {Users.Count} usuarios");
        HeaderState.CurrentState = UIState.Success(data: "Sistema listo");
        ActionsState.CurrentState = UIState.Success(data: "Acciones disponibles");
    }

    [RelayCommand]
    private void AddUser()
    {
        ActionsState.CurrentState = UIState.Loading("Agregando nuevo usuario...");

        Task.Delay(1500).ContinueWith(_ =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var newUser = new User
                {
                    Name = $"Usuario {Users.Count + 1}",
                    Email = $"user{Users.Count + 1}@email.com",
                    Avatar = "👤"
                };
                Users.Add(newUser);

                ActionsState.CurrentState = UIState.Success(data: "Usuario agregado");

                if (ListState.CurrentState.CurrentState == StateType.Empty)
                {
                    ListState.CurrentState = UIState.Success(data: $"{Users.Count} usuarios");
                }
                else
                {
                    var currentState = ListState.CurrentState;
                    ListState.CurrentState = new UIState(
                        currentState.CurrentState,
                        currentState.Message,
                        currentState.Image,
                        currentState.ShowRetry,
                        currentState.RetryAction,
                        data: $"{Users.Count} usuarios",
                        parameters: currentState.Parameters
                    );
                }

                HeaderState.CurrentState = UIState.Success(data: $"Usuarios: {Users.Count}");

                _stateManager.CurrentState = UIState.Custom("Usuario agregado", "✅");
                Task.Delay(2000).ContinueWith(__ =>
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (_stateManager.CurrentState.CurrentState == StateType.Custom)
                            _stateManager.CurrentState = UIState.Success();
                    });
                });
            });
        });
    }

    [ObservableProperty]
    private int _onlineUsersCount = 0;

    [RelayCommand]
    private void SetListLoading() => ListState.CurrentState = UIState.Loading("Cargando manualmente...");

    [RelayCommand]
    private void SetListEmpty() => ListState.CurrentState = UIState.Empty("Lista vacía manual", "📭");

    [RelayCommand]
    private void SetListError() => ListState.CurrentState = UIState.Error("Error manual", showRetry: true);

    [RelayCommand]
    private void SetListOffline() => ListState.CurrentState = UIState.Offline("Modo offline manual");

    [RelayCommand]
    private void SetListCustom() => ListState.CurrentState = UIState.Custom("Estado personalizado manual", "🎯");

    [RelayCommand]
    private async Task DemoListStatesAsync()
    {
        var states = new[]
        {
            (StateType.Loading, "Cargando lista..."),
            (StateType.Success, "¡Lista cargada!"),
            (StateType.Empty, "Lista vacía"),
            (StateType.Error, "Error en lista"),
            (StateType.Offline, "Lista offline"),
            (StateType.Custom, "Lista personalizada")
        };

        foreach (var (stateType, message) in states)
        {
            ListState.CurrentState = stateType switch
            {
                StateType.Loading => UIState.Loading(message),
                StateType.Success => UIState.Success(data: "5 usuarios"),
                StateType.Empty => UIState.Empty(message),
                StateType.Error => UIState.Error(message, showRetry: true),
                StateType.Offline => UIState.Offline(message),
                StateType.Custom => UIState.Custom(message, "🎭"),
                _ => UIState.Custom("Estado desconocido")
            };

            await Task.Delay(1500); 
        }

        ListState.CurrentState = UIState.Success(data: "Demo de lista completado");
    }
}