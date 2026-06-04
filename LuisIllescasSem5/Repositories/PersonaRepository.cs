using SQLite;
using LuisIllescasSem5.Models;

namespace LuisIllescasSem5.Repositories
{
    public class PersonaRepository
    {
        private readonly SQLiteAsyncConnection _database;

        public PersonaRepository(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Persona>().Wait();
        }

        public Task<List<Persona>> ObtenerPersonas()
        {
            return _database.Table<Persona>().ToListAsync();
        }

        public Task<Persona> ObtenerPersonaPorCodigo(int codigo)
        {
            return _database.Table<Persona>()
                .Where(p => p.Codigo == codigo)
                .FirstOrDefaultAsync();
        }

        public Task<int> AgregarPersona(Persona persona)
        {
            return _database.InsertAsync(persona);
        }

        public Task<int> ActualizarPersona(Persona persona)
        {
            return _database.UpdateAsync(persona);
        }

        public Task<int> EliminarPersona(Persona persona)
        {
            return _database.DeleteAsync(persona);
        }
    }
}