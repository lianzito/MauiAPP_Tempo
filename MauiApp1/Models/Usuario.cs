using System;
using System.Collections.Generic;
using System.Text;

using SQLite;

namespace MauiApp1.Models
{
    [SQLite.Table("Usuarios")]
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        [Unique]
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty; 

        public (bool IsValid, string Message) Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome)) return (false, "O nome é obrigatório.");
            if (DataNascimento > DateTime.Now) return (false, "Data de nascimento inválida.");
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@")) return (false, "Email inválido.");
            if (string.IsNullOrWhiteSpace(Senha) || Senha.Length < 6) return (false, "Senha curta (min 6).");
            return (true, "Sucesso");
        }
    }
}