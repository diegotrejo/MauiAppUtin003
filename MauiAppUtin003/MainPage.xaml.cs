using Microsoft.Maui.Storage;

namespace MauiAppUtin003
{
    public partial class MainPage : ContentPage
    {
        private Personas personas = new Personas("empresaxyz.db");
        private Persona persona;

        public MainPage()
        {
            InitializeComponent();

            LeerDesdePreferences();
            txtId.Text = persona.Id.ToString();
            txtNombre.Text = persona.Nombre;
            txtApellido.Text = persona.Apellido;
            txtEdad.Text = persona.Edad.ToString();
            txtDireccion.Text = persona.Direccion;
        }

        private void GuardarEnPreferences()
        {
            Preferences.Set("id", persona.Id);
            Preferences.Set("nombre", persona.Nombre);
            Preferences.Set("apellido", persona.Apellido);
            Preferences.Set("edad", persona.Edad);
            Preferences.Set("direccion", persona.Direccion);
        }

        private void LeerDesdePreferences()
        {
            if (persona == null)
                persona = new Persona();

            persona.Id = Preferences.Get("id", 0);
            persona.Nombre = Preferences.Get("nombre", "");
            persona.Apellido = Preferences.Get("apellido", "");
            persona.Edad = Preferences.Get("edad", 0);
            persona.Direccion = Preferences.Get("direccion", "");
        }

        private void btnGuardar_Clicked(object sender, EventArgs e)
        {
            try
            {
                persona.Id = int.Parse(txtId.Text);
                persona.Nombre = txtNombre.Text;
                persona.Apellido = txtApellido.Text;
                persona.Edad = int.Parse(txtEdad.Text);
                persona.Direccion = txtDireccion.Text;
                personas.Update(persona);
                GuardarEnPreferences();
                DisplayAlert("Success", "Persona actualizada exitosamente.", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void btnLeer_Clicked(object sender, EventArgs e)
        {
            persona = personas.ReadById(int.Parse(txtId.Text));
            if (persona != null)
            {
                txtNombre.Text = persona.Nombre;
                txtApellido.Text = persona.Apellido;
                txtEdad.Text = persona.Edad.ToString();
                txtDireccion.Text = persona.Direccion;
            }
            else
            {
                DisplayAlert("Info", "Persona no encontrada.", "OK");
            }
        }

        private void btnCrear_Clicked(object sender, EventArgs e)
        {
            try {
                persona = personas.Create(
                    int.Parse(txtId.Text),
                    txtNombre.Text,
                    txtApellido.Text,
                    int.Parse(txtEdad.Text),
                    txtDireccion.Text
                );
                GuardarEnPreferences();
                DisplayAlert("Success", "Persona creada exitosamente.", "OK");
            }
            catch (Exception ex) {
                DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void btnEliminar_Clicked(object sender, EventArgs e)
        {
            try
            {
                personas.Delete(int.Parse(txtId.Text));
                txtNombre.Text = "";
                txtApellido.Text = "";
                txtEdad.Text = "";
                txtDireccion.Text = "";
                txtId.Text = "";

                DisplayAlert("Success", "Persona eliminada exitosamente.", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }
}
