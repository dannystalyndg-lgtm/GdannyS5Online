using System;
using System.Linq;
using Microsoft.Maui.Controls;
using GdannyS5Online.Models;

namespace GdannyS5Online.Views
{
    public partial class vPersona : ContentPage
    {
        private Persona personaSeleccionada;

        // Constructor obligatorio para inicializar los componentes del XAML
        public vPersona()
        {
            InitializeComponent();
        }

        // Evento del botón "Agregar Persona"
        private void btnAgregar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            // Validar que el campo no esté vacío
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                lblMensaje.Text = "⚠️ Ingrese un nombre válido.";
                return;
            }

            // Agregar persona
            App.personRepository.AddNewPerson(txtNombre.Text);

            // Mostrar mensaje del repositorio
            lblMensaje.Text = App.personRepository.mensaje;

            // Limpiar campo y refrescar lista
            txtNombre.Text = string.Empty;
            RefrescarLista();
        }

        // Evento del botón "Listar Personas"
        private void btnListar_Clicked(object sender, EventArgs e)
        {
            RefrescarLista();
        }

        // Evento del botón "Actualizar Persona"
        private void btnActualizar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (personaSeleccionada == null)
            {
                lblMensaje.Text = "⚠️ Seleccione una persona de la lista.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                lblMensaje.Text = "⚠️ Ingrese el nuevo nombre.";
                return;
            }

            App.personRepository.UpdatePerson(personaSeleccionada.Id, txtNombre.Text);
            lblMensaje.Text = App.personRepository.mensaje;

            txtNombre.Text = string.Empty;
            personaSeleccionada = null;
            RefrescarLista();
        }

        // Evento del botón "Eliminar Persona"
        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (personaSeleccionada == null)
            {
                lblMensaje.Text = "⚠️ Seleccione una persona de la lista.";
                return;
            }

            bool confirmar = await DisplayAlert("Confirmar eliminación",
                $"¿Desea eliminar a {personaSeleccionada.Nombre}?",
                "Sí", "No");

            if (confirmar)
            {
                App.personRepository.DeletePerson(personaSeleccionada.Id);
                lblMensaje.Text = App.personRepository.mensaje;

                txtNombre.Text = string.Empty;
                personaSeleccionada = null;
                RefrescarLista();
            }
        }

        // Evento al seleccionar una persona de la lista
        private void listaPersonas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            personaSeleccionada = e.CurrentSelection.FirstOrDefault() as Persona;

            if (personaSeleccionada != null)
            {
                txtNombre.Text = personaSeleccionada.Nombre;
                lblMensaje.Text = $"🧍 Seleccionado: {personaSeleccionada.Nombre}";
            }
        }

        // Método auxiliar para refrescar la lista
        private void RefrescarLista()
        {
            var lista = App.personRepository.GetAllPeople();

            if (lista == null || lista.Count == 0)
            {
                lblMensaje.Text = "📋 No hay personas registradas.";
                listaPersonas.ItemsSource = null;
            }
            else
            {
                lblMensaje.Text = $"Se encontraron {lista.Count} personas.";
                listaPersonas.ItemsSource = lista;
            }
        }
    }
}
