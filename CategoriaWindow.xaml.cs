using Proyecto_Final_UD2_KarolSerranoMartín.Models;
using System.Windows;

namespace Proyecto_Final_UD2_KarolSerranoMartín;

public partial class CategoriaWindow : Window
{
    // Categoría resultante (copia): MainWindow la guarda en la BD si se acepta la ventana
    public Category Categoria { get; private set; }

    // categoria = null → nueva categoría; categoria != null → editar esa categoría
    public CategoriaWindow(Category? categoria = null)
    {
        InitializeComponent();

        if (categoria is null)
        {
            Categoria = new Category();
            lblTitulo.Text = "NUEVA CATEGORÍA";
            Title = "Nueva categoría";
        }
        else
        {
            // Se trabaja con una copia para no modificar la lista si se pulsa Cancelar
            Categoria = new Category
            {
                Id = categoria.Id,
                Name = categoria.Name,
                Description = categoria.Description
            };

            lblTitulo.Text = "EDITAR CATEGORÍA";
            Title = "Editar categoría";
            txtNombre.Text = categoria.Name;
            txtDescripcion.Text = categoria.Description;
        }

        txtNombre.Focus();
    }

    // Validar el nombre y cerrar la ventana con resultado "aceptado"
    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            txtError.Text = "El nombre es obligatorio.";
            txtError.Visibility = Visibility.Visible;
            return;
        }

        Categoria.Name = txtNombre.Text.Trim();
        Categoria.Description = txtDescripcion.Text.Trim();

        DialogResult = true;
    }
}