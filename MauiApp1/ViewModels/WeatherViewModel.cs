using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Models;
using MauiApp1.Services;
using System.Collections.ObjectModel;

namespace MauiApp1.ViewModels
{
    public partial class WeatherViewModel : ObservableObject
    {
        private readonly DatabaseService _dbService;
        private readonly WeatherService _weatherService;
        private int _usuarioId;

        [ObservableProperty]
        string cidadeBusca = string.Empty;

        [ObservableProperty]
        string? resultadoTexto;

        [ObservableProperty]
        DateTime dataInicio = DateTime.Now.AddDays(-7);

        [ObservableProperty]
        DateTime dataFim = DateTime.Now;

        public ObservableCollection<HistoricoConsulta> Historico { get; } = new();

        public WeatherViewModel(DatabaseService dbService, WeatherService weatherService)
        {
            _dbService = dbService;
            _weatherService = weatherService;
        }

        public async Task OnAppearingAsync()
        {
            _usuarioId = Preferences.Get("UsuarioLogadoId", 0);
            await CarregarHistorico();
        }

        [RelayCommand]
        async Task BuscarPrevisao()
        {
            if (string.IsNullOrWhiteSpace(CidadeBusca)) return;

            var dados = await _weatherService.GetPrevisaoAsync(CidadeBusca);

            if (dados.Temp != null && dados.Descricao != null)
            {
                ResultadoTexto = $"Em {CidadeBusca}: {dados.Temp}, {dados.Descricao}";

                var registro = new HistoricoConsulta
                {
                    UsuarioId = _usuarioId,
                    Cidade = CidadeBusca,
                    DataConsulta = DateTime.Now,
                    Temperatura = dados.Temp,
                    Descricao = dados.Descricao
                };
                await _dbService.AdicionarHistoricoAsync(registro);
                await CarregarHistorico();
            }
            else
            {
                ResultadoTexto = "Cidade não encontrada ou erro na API.";
            }
        }

        [RelayCommand]
        async Task CarregarHistorico()
        {
            var lista = await _dbService.GetHistoricoPorUsuarioEDataAsync(_usuarioId, DataInicio, DataFim);
            Historico.Clear();
            foreach (var item in lista)
            {
                Historico.Add(item);
            }
        }
    }
}