using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.Models;
using MauiApp1.Services;

namespace MauiApp1.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly DatabaseService _dbService;

        [ObservableProperty]
        string nome;
        [ObservableProperty]
        DateTime dataNascimento = DateTime.Now;
        [ObservableProperty]
        string email;
        [ObservableProperty]
        string senha;

        public RegisterViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        [RelayCommand]
        async Task Cadastrar()
        {
            var novoUsuario = new Usuario
            {
                Nome = Nome,
                DataNascimento = DataNascimento,
                Email = Email,
                Senha = Senha
            };

            var validacao = novoUsuario.Validar();
            if (!validacao.IsValid)
            {
                await Shell.Current.DisplayAlert("Erro", validacao.Message, "OK");
                return;
            }

            var sucesso = await _dbService.SalvarUsuarioAsync(novoUsuario);
            if (sucesso)
            {
                await Shell.Current.DisplayAlert("Sucesso", "Usuário cadastrado!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "Este email já está cadastrado.", "OK");
            }
        }
    }
}

