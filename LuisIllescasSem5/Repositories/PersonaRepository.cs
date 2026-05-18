using SQLite;
using LuisIllescasSem5.Models;
using LuisIllescasSem5.Utils;

namespace LuisIllescasSem5.Repositories
{
    public class PersonaRepository
    {
        private readonly SQLiteAsyncConnection database;

        public PersonaRepository()
        {
            string dbPath = FileAccessHelper.GetLocalFilePath("persona.db3");

            database = new SQLiteAsyncConnection(dbPath);
            database.CreateTableAsync<Persona>().Wait();
        }

        public Task<int> GuardarPersona(Persona persona)
        {
            return database.InsertAsync(persona);
        }

        public Task<List<Persona>> ObtenerPersonas()
        {
            return database.Table<Persona>().ToListAsync();
        }

        public Task<int> EliminarPersona(Persona persona)
        {
            return database.DeleteAsync(persona);
        }

        public async Task ReiniciarIdSiTablaEstaVacia()
        {
            int total = await database.Table<Persona>().CountAsync();

            if (total == 0)
            {
                await database.ExecuteAsync("DELETE FROM sqlite_sequence WHERE name = 'Persona'");
            }
        }
    }
}