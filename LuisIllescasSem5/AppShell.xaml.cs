using LuisIllescasSem5.Views;

namespace LuisIllescasSem5
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(vAgregarPersona), typeof(vAgregarPersona));
            Routing.RegisterRoute(nameof(vActElim), typeof(vActElim));
        }
    }
}