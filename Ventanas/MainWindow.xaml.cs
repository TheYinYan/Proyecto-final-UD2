using System;
using System.Windows;
using System.Windows.Controls;
using Proyecto_final_UD2.Database;
using Proyecto_final_UD2.Models;

namespace Proyecto_final_UD2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Db.Inicializar();

            CargarCategorias();
            CargarPrendas();
        }

        private void CargarCategorias()
        {
            lstCategorias.ItemsSource = CategoriaDb.ObtenerTodos();
            cmbCategoria.ItemsSource = CategoriaDb.ObtenerTodos();
        }

        private void CargarPrendas()
        {
            lstPrendas.ItemsSource = PrendaDb.ObtenerTodos();
        }

        private void AplicarFiltros()
        {
            string texto = txtBuscar.Text.Trim();
            int? categoriaId = null;

            if (lstCategorias.SelectedItem is Categoria seleccionada)
            {
                categoriaId = seleccionada.Id;
            }

            lstPrendas.ItemsSource = PrendaDb.Buscar(texto, categoriaId);
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void btnVerTodas_Click(object sender, RoutedEventArgs e)
        {
            lstCategorias.SelectedItem = null;
            txtBuscar.Clear();

            btnEditarCategoria.IsEnabled = false;
            btnEliminarCategoria.IsEnabled = false;

            CargarPrendas();
        }

        private void btnAñadir_Click(object sender, RoutedEventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Introduce el nombre de la prenda.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombre.Focus();
                return;
            }

            if (cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Selecciona una categoría.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbTipoPrenda.SelectedItem == null)
            {
                MessageBox.Show("Selecciona el tipo de prenda.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbTemporada.SelectedItem == null)
            {
                MessageBox.Show("Selecciona la temporada.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Prenda prenda = new Prenda
            {
                Nombre = txtNombre.Text.Trim(),
                CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue),
                TipoPrenda = cmbTipoPrenda.Text.Trim(),
                Color = txtColor.Text.Trim(),
                Temporada = cmbTemporada.Text.Trim(),
                Estilo = txtEstilo.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Icono = cmbIcono.Text.Trim()
            };

            if (lstPrendas.SelectedItem != null)
            {
                Prenda seleccionada = (Prenda)lstPrendas.SelectedItem;
                prenda.Id = seleccionada.Id;

                PrendaDb.Actualizar(prenda);
                MessageBox.Show("Prenda modificada correctamente.", "Mi Ropero", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                PrendaDb.Insertar(prenda);
                MessageBox.Show("Prenda añadida correctamente.", "Mi Ropero", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            AplicarFiltros();
            LimpiarFormulario();
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (lstPrendas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una prenda.");
                return;
            }

            Prenda seleccionada = (Prenda)lstPrendas.SelectedItem;

            MessageBoxResult resultado = MessageBox.Show(
                "¿Seguro que quieres eliminar esta prenda?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                PrendaDb.Eliminar(seleccionada.Id);

                MessageBox.Show("Prenda eliminada correctamente.", "Mi Ropero", MessageBoxButton.OK, MessageBoxImage.Information);

                AplicarFiltros();
                LimpiarFormulario();
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            lstPrendas.SelectedItem = null;

            txtNombre.Clear();
            cmbTipoPrenda.SelectedIndex = -1;
            txtColor.Clear();
            cmbTemporada.SelectedIndex = -1;
            txtEstilo.Clear();
            txtDescripcion.Clear();
            cmbIcono.SelectedIndex = -1;
            cmbCategoria.SelectedIndex = -1;

            txtBtnAñadir.Text = "Añadir prenda";
            btnEliminar.IsEnabled = false;
        }

        private void lstPrendas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstPrendas.SelectedItem == null)
            {
                return;
            }

            Prenda seleccionada = (Prenda)lstPrendas.SelectedItem;

            txtNombre.Text = seleccionada.Nombre;
            cmbTipoPrenda.Text = seleccionada.TipoPrenda;
            txtColor.Text = seleccionada.Color;
            cmbTemporada.Text = seleccionada.Temporada;
            txtEstilo.Text = seleccionada.Estilo;
            txtDescripcion.Text = seleccionada.Descripcion;
            cmbIcono.Text = seleccionada.Icono;
            cmbCategoria.SelectedValue = seleccionada.CategoriaId;

            txtBtnAñadir.Text = "Guardar cambios";
            btnEliminar.IsEnabled = true;
        }

        private void btnNuevaCategoria_Click(object sender, RoutedEventArgs e)
        {
            FormularioCategorias ventana = new FormularioCategorias
            {
                Owner = this
            };

            if (ventana.ShowDialog() == true)
            {
                CargarCategorias();
            }
        }

        private void btnEditarCategoria_Click(object sender, RoutedEventArgs e)
        {
            if (lstCategorias.SelectedItem is not Categoria seleccionada)
            {
                MessageBox.Show("Selecciona una categoría.");
                return;
            }

            FormularioCategorias ventana = new FormularioCategorias(seleccionada)
            {
                Owner = this
            };

            if (ventana.ShowDialog() == true)
            {
                CargarCategorias();
            }
        }

        private void lstCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstCategorias.SelectedItem == null)
            {
                return;
            }

            btnEditarCategoria.IsEnabled = true;
            btnEliminarCategoria.IsEnabled = true;

            AplicarFiltros();
        }

        private void btnEliminarCategoria_Click(object sender, RoutedEventArgs e)
        {
            if (lstCategorias.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una categoría.");
                return;
            }

            Categoria seleccionada = (Categoria)lstCategorias.SelectedItem;

            MessageBoxResult resultado = MessageBox.Show(
                "¿Seguro que quieres eliminar esta categoría y sus prendas?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                CategoriaDb.Eliminar(seleccionada.Id);

                CargarCategorias();
                CargarPrendas();
                LimpiarFormulario();

                btnEditarCategoria.IsEnabled = false;
                btnEliminarCategoria.IsEnabled = false;
            }
        }
    }
}
