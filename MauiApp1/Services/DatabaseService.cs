using System;
using System.Collections.Generic;
using System.Text;

using SQLite;
using MauiApp1.Models;

namespace MauiApp1.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        async Task Init()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "WeatherApp.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<Usuario>();
            await _database.CreateTableAsync<HistoricoConsulta>();
        }

        public async Task<Usuario> GetUsuarioPorEmailSenhaAsync(string email, string senha)
        {
            await Init();
            return await _database.Table<Usuario>()
                            .Where(u => u.Email == email && u.Senha == senha)
                            .FirstOrDefaultAsync();
        }

        public async Task<bool> SalvarUsuarioAsync(Usuario usuario)
        {
            await Init();
            try
            {
                await _database.InsertAsync(usuario);
                return true;
            }
            catch 
            {
                return false;
            }
        }

        public async Task AdicionarHistoricoAsync(HistoricoConsulta historico)
        {
            await Init();
            await _database.InsertAsync(historico);
        }

        public async Task<List<HistoricoConsulta>> GetHistoricoPorUsuarioEDataAsync(int usuarioId, DateTime? inicio, DateTime? fim)
        {
            await Init();
            var query = _database.Table<HistoricoConsulta>().Where(h => h.UsuarioId == usuarioId);

            if (inicio.HasValue)
                query = query.Where(h => h.DataConsulta >= inicio.Value);

            if (fim.HasValue)
            {
                var fimDia = fim.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(h => h.DataConsulta <= fimDia);
            }

            return await query.OrderByDescending(h => h.DataConsulta).ToListAsync();
        }
    }
}

