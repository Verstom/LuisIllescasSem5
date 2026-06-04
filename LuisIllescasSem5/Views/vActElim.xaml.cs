using LuisIllescasSem5.Models;

namespace LuisIllescasSem5.Views;

[QueryProperty(nameof(Codigo), "codigo")]
public partial class vActElim : ContentPage
{
    private Persona personaActual;

    private string codigo;

    public string Codigo
    {
        get => codigo;
        set
        {
            codigo = value;
            CargarPersona();
        }
    }

    public vActElim()
    {
        InitializeComponent();
    }

    private async void CargarPersona()
    {
        if (!int.TryParse(Codigo, out int codigoPersona))
            return;

        personaActual = await App.PersonaRepo.ObtenerPersonaPorCodigo(codigoPersona);

        if (personaActual == null)
        {
            await DisplayAlert("Error", "No se encontró la persona", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        txtCodigo.Text = personaActual.Codigo.ToString();
        txtNombre.Text = personaActual.Nombre;
        txtApellido.Text = personaActual.Apellido;
        txtEdad.Text = personaActual.Edad.ToString();
    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        if (personaActual == null)
        {
            await DisplayAlert("Error", "No hay persona seleccionada", "OK");
            return;
        }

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

        personaActual.Nombre = txtNombre.Text;
        personaActual.Apellido = txtApellido.Text;
        personaActual.Edad = edad;

        await App.PersonaRepo.ActualizarPersona(personaActual);

        await DisplayAlert("Éxito", "Persona actualizada correctamente", "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        if (personaActual == null)
        {
            await DisplayAlert("Error", "No hay persona seleccionada", "OK");
            return;
        }

        bool confirmar = await DisplayAlert(
            "Confirmar",
            $"¿Eliminar a {personaActual.Nombre} {personaActual.Apellido}?",
            "Sí",
            "No"
        );

        if (!confirmar)
            return;

        await App.PersonaRepo.EliminarPersona(personaActual);

        await DisplayAlert("Éxito", "Persona eliminada correctamente", "OK");

        await Shell.Current.GoToAsync("..");
    }
}