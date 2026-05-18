using LuisIllescasSem5.Models;
using LuisIllescasSem5.Repositories;

namespace LuisIllescasSem5.Views;

public partial class vPersona : ContentPage
{
    private readonly PersonaRepository _repo;

    public vPersona()
    {
        InitializeComponent();
        _repo = new PersonaRepository();
    }

    private async void btnInsertar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            await DisplayAlert("Aviso", "Ingrese nombre", "OK");
            return;
        }

        Persona persona = new Persona
        {
            Nombre = txtNombre.Text.Trim(),
        };

        await _repo.GuardarPersona(persona);

        await DisplayAlert("Info", "Persona guardada correctamente", "OK");

        txtNombre.Text = string.Empty;

        await CargarLista();
    }

    private async void btnListar_Clicked(object sender, EventArgs e)
    {
        await CargarLista();
    }

    private async Task CargarLista()
    {
        listaPersonas.ItemsSource = await _repo.ObtenerPersonas();
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        Button boton = sender as Button;
        Persona persona = boton?.CommandParameter as Persona;

        if (persona == null)
            return;

        bool confirmar = await DisplayAlert(
            "Eliminar",
            $"¿Eliminar a {persona.Nombre}?",
            "Sí",
            "No"
        );

        if (confirmar)
        {
            await _repo.EliminarPersona(persona);
            await DisplayAlert("Info", "Persona eliminada correctamente", "OK");
            await CargarLista();
        }
    }
}