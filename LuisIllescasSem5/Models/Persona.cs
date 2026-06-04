using SQLite;

namespace LuisIllescasSem5.Models
{
    public class Persona
    {
        [PrimaryKey, AutoIncrement]
        public int Codigo { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public int Edad { get; set; }
    }
}