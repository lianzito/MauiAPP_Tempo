using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Services;
using MauiApp1.Views;

namespace MauiApp1.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly DatabaseService _dbService;

        [ObservableProperty]
        string email;

        [ObservableProperty]
        string senha;

        public LoginViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [RelayCommand]
        async Task Login()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
            {
                await Shell.Current.DisplayAlert("Erro", "Preencha todos os campos", "OK");
                return;
            }

            var usuario = await _dbService.GetUsuarioPorEmailSenhaAsync(Email, Senha);
            if (usuario != null)
            {
                Preferences.Set("UsuarioLogadoId", usuario.Id);

                await Shell.Current.GoToAsync($"//{nameof(WeatherPage)}");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Email ou senha incorretos", "OK");
            }
        }

        [RelayCommand]
        async Task IrParaCadastro()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }
    }
}