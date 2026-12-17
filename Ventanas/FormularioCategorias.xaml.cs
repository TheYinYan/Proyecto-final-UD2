using System.Windows;
using Proyecto_final_UD2.Database;
using Proyecto_final_UD2.Models;

namespace Proyecto_final_UD2
{
    public partial class FormularioCategorias : Window
    {
        private readonly Categoria? categoriaEditar;

        public FormularioCategorias(Categoria? categoria = null)
        {
            InitializeComponent();
            categoriaEditar = categoria;

            if (categoriaEditar == null)
            {
                Title = "Nueva categoría";
            }
            else
            {
                Title = "Editar categoría";
                txtNombre.Text = categoriaEditar.Nombre;
                txtDescripcion.Text = categoriaEditar.Descripcion;
                txtIcono.Text = categoriaEditar.Icono;
            }

            Loaded += (_, _) => txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show(
                    "Introduce el nombre de la categoría.",
                    "Categoría",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );
                txtNombre.Focus();
                return;
            }

            if (categoriaEditar == null)
            {
                CategoriaDb.Insertar(new Categoria
                {
                    Nombre = nombre,
                    Descripcion = txtDescripcion.Text.Trim(),
                    Icono = txtIcono.Text.Trim()
                });
            }
            else
            {
                categoriaEditar.Nombre = nombre;
                categoriaEditar.Descripcion = txtDescripcion.Text.Trim();
                categoriaEditar.Icono = txtIcono.Text.Trim();
                CategoriaDb.Actualizar(categoriaEditar);
            }

            DialogResult = true;
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
