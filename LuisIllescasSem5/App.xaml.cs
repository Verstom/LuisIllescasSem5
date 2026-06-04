using LuisIllescasSem5.Repositories;
using LuisIllescasSem5.Utils;

namespace LuisIllescasSem5
{
    public partial class App : Application
    {
        public static PersonaRepository PersonaRepo { get; private set; }

        public App()
        {
            InitializeComponent();

            string dbPath = FileAccesHelper.GetLocalFilePath("personas.db3");
            PersonaRepo = new PersonaRepository(dbPath);

            MainPage = new AppShell();
        }
    }
}