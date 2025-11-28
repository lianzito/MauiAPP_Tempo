using System;
using System.Collections.Generic;
using System.Text;

using SQLite;

namespace MauiApp1.Models
{
    [SQLite.Table("Historico")]
    public class HistoricoConsulta
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Cidade { get; set; } = string.Empty;
        public DateTime DataConsulta { get; set; }
        public string Temperatura { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }
}

