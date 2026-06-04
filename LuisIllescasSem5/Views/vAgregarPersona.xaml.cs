using LuisIllescasSem5.Models;

namespace LuisIllescasSem5.Views;

public partial class vAgregarPersona : ContentPage
{
    public vAgregarPersona()
    {
        InitializeComponent();
    }

    private async void btnAgregar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtEdad.Text))
        {
            await DisplayAlert("Error", "Complete todos los campos", "OK");
            return;
        }

        if (!int.TryParse(txtEdad.Text, out int edad))
        {
            await DisplayAlert("Error", "La edad debe ser un número", "OK");
            return;
        }

        Persona persona = new Persona
        {
            Nombre = txtNombre.Text,
            Apellido = txtApellido.Text,
            Edad = edad
        };

        await App.PersonaRepo.AgregarPersona(persona);

        await DisplayAlert("Éxito", "Persona agregada correctamente", "OK");

        await Shell.Current.GoToAsync("..");
    }
}