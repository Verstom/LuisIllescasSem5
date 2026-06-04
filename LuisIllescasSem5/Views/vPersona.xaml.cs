using LuisIllescasSem5.Models;

namespace LuisIllescasSem5.Views;

public partial class vPersona : ContentPage
{
    public vPersona()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CargarPersonas();

        cvPersonas.SelectedItem = null;
    }

    private async Task CargarPersonas()
    {
        var lista = await App.PersonaRepo.ObtenerPersonas();

        cvPersonas.ItemsSource = lista;

        lblTotal.Text = $"{lista.Count} registros";
    }

    private async void btnAgregar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(vAgregarPersona));
    }

    private async void cvPersonas_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        Persona personaSeleccionada = e.CurrentSelection.FirstOrDefault() as Persona;

        if (personaSeleccionada == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(vActElim)}?codigo={personaSeleccionada.Codigo}");
    }
}