using Proyecto_Final_UD2_KarolSerranoMartín.Models;
using System.Globalization;
using System.Windows;

namespace Proyecto_Final_UD2_KarolSerranoMartín;

public partial class ProductoWindow : Window
{
    // Producto resultante (copia): MainWindow lo guarda en la BD si se acepta la ventana
    public Product Producto { get; private set; }

    // producto = null → nuevo producto; producto != null → editar ese producto
    public ProductoWindow(List<Category> categorias, Product? producto = null)
    {
        InitializeComponent();
        cmbCategoria.ItemsSource = categorias;

        if (producto is null)
        {
            Producto = new Product();
            lblTitulo.Text = "NUEVO PRODUCTO";
            Title = "Nuevo producto";
            chkDisponible.IsChecked = true;
            cmbCategoria.SelectedIndex = categorias.Count > 0 ? 0 : -1;
        }
        else
        {
            // Se trabaja con una copia para no modificar la tabla si se pulsa Cancelar
            Producto = new Product
            {
                Id = producto.Id,
                Name = producto.Name,
                Description = producto.Description,
                Price = producto.Price,
                Stock = producto.Stock,
                Available = producto.Available,
                CategoryId = producto.CategoryId,
                CategoryName = producto.CategoryName
            };

            lblTitulo.Text = "EDITAR PRODUCTO";
            Title = "Editar producto";
            txtNombre.Text = producto.Name;
            txtDescripcion.Text = producto.Description;
            txtPrecio.Text = producto.Price.ToString("0.00", CultureInfo.CurrentCulture);
            txtStock.Text = producto.Stock.ToString();
            cmbCategoria.SelectedValue = producto.CategoryId;
            chkDisponible.IsChecked = producto.Available;
        }

        txtNombre.Focus();
    }

    // Validar los campos y cerrar la ventana con resultado "aceptado"
    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MostrarError("El nombre es obligatorio.");
            return;
        }

        // Se aceptan tanto "2,50" como "2.50"
        var textoPrecio = txtPrecio.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(textoPrecio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var precio)
            || precio < 0)
        {
            MostrarError("El precio debe ser un número mayor o igual que 0.");
            return;
        }

        if (!int.TryParse(txtStock.Text.Trim(), out var stock) || stock < 0)
        {
            MostrarError("El stock debe ser un número entero mayor o igual que 0.");
            return;
        }

        if (cmbCategoria.SelectedValue is not int categoriaId)
        {
            MostrarError("Selecciona una categoría.");
            return;
        }

        Producto.Name = txtNombre.Text.Trim();
        Producto.Description = txtDescripcion.Text.Trim();
        Producto.Price = precio;
        Producto.Stock = stock;
        Producto.CategoryId = categoriaId;
        Producto.Available = chkDisponible.IsChecked == true;

        DialogResult = true;
    }

    private void MostrarError(string mensaje)
    {
        txtError.Text = mensaje;
        txtError.Visibility = Visibility.Visible;
    }
}
