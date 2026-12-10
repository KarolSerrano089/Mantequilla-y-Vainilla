using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Proyecto_Final_UD2_KarolSerranoMartín.Data;
using Proyecto_Final_UD2_KarolSerranoMartín.Models;

namespace Proyecto_Final_UD2_KarolSerranoMartín;

public partial class MainWindow : Window
{
    private int _selectedProductId;

    public MainWindow()
    {
        InitializeComponent();

        try
        {
            Database.Initialize();
            LoadCategories();
            LoadProducts();
            ClearProductForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo iniciar la base de datos.\n\n{ex.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LoadCategories()
    {
        var selectedId = (lstCategorias.SelectedItem as Category)?.Id;
        var categories = Database.GetCategories(txtBuscarCategoria.Text);

        lstCategorias.ItemsSource = categories;
        if (selectedId.HasValue)
            lstCategorias.SelectedItem = categories.FirstOrDefault(c => c.Id == selectedId.Value);

        var filterId = (cmbFiltroCategoria.SelectedValue as int?);
        var allCategories = Database.GetCategories();
        var filterItems = new List<Category> { new() { Id = 0, Name = "Todas las categorías" } };
        filterItems.AddRange(allCategories);

        cmbFiltroCategoria.ItemsSource = filterItems;
        cmbFiltroCategoria.DisplayMemberPath = "Name";
        cmbFiltroCategoria.SelectedValuePath = "Id";
        cmbFiltroCategoria.SelectedValue = filterId ?? 0;

        cmbCategoriaProducto.ItemsSource = allCategories;
        cmbCategoriaProducto.DisplayMemberPath = "Name";
        cmbCategoriaProducto.SelectedValuePath = "Id";
    }

    private void LoadProducts()
    {
        int? categoryId = null;
        if (cmbFiltroCategoria.SelectedValue is int id && id > 0)
            categoryId = id;

        // Si se selecciona una categoría en el panel izquierdo, también se aplica al listado.
        if (lstCategorias.SelectedItem is Category selectedCategory)
            categoryId = selectedCategory.Id;

        dgProductos.ItemsSource = Database.GetProducts(txtBuscarProducto.Text, categoryId);
    }

    private void txtBuscarCategoria_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded) LoadCategories();
    }

    private void txtBuscarProducto_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsLoaded) LoadProducts();
    }

    private void cmbFiltroCategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
        {
            lstCategorias.SelectedItem = null;
            LoadProducts();
        }
    }

    private void lstCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) LoadProducts();
    }

    private void dgProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgProductos.SelectedItem is Product product)
            ShowProduct(product);
    }

    private void ShowProduct(Product product)
    {
        _selectedProductId = product.Id;
        txtNombre.Text = product.Name;
        txtDescripcion.Text = product.Description;
        txtPrecio.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
        txtStock.Text = product.Stock.ToString();
        cmbCategoriaProducto.SelectedValue = product.CategoryId;
        chkDisponible.IsChecked = product.Available;
    }

    private void ClearProductForm()
    {
        _selectedProductId = 0;
        txtNombre.Clear();
        txtDescripcion.Clear();
        txtPrecio.Clear();
        txtStock.Text = "0";
        chkDisponible.IsChecked = true;
        if (cmbCategoriaProducto.Items.Count > 0)
            cmbCategoriaProducto.SelectedIndex = 0;
        dgProductos.SelectedItem = null;
        txtNombre.Focus();
    }

    private void btnNuevoProducto_Click(object sender, RoutedEventArgs e) => ClearProductForm();
    private void btnLimpiar_Click(object sender, RoutedEventArgs e) => ClearProductForm();

    private void btnEditarProducto_Click(object sender, RoutedEventArgs e)
    {
        if (dgProductos.SelectedItem is Product product)
            ShowProduct(product);
        else
            MessageBox.Show("Selecciona primero un producto de la lista.",
                "Editar producto", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void btnGuardarProducto_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MessageBox.Show("Escribe el nombre del producto.", "Validación",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            txtNombre.Focus();
            return;
        }

        if (!decimal.TryParse(txtPrecio.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var price)
            || price < 0)
        {
            MessageBox.Show("Introduce un precio válido y no negativo.", "Validación",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            txtPrecio.Focus();
            return;
        }

        if (!int.TryParse(txtStock.Text, out var stock) || stock < 0)
        {
            MessageBox.Show("El stock debe ser un número entero igual o superior a cero.",
                "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtStock.Focus();
            return;
        }

        if (cmbCategoriaProducto.SelectedValue is not int categoryId)
        {
            MessageBox.Show("Selecciona una categoría.", "Validación",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            Database.SaveProduct(new Product
            {
                Id = _selectedProductId,
                Name = txtNombre.Text.Trim(),
                Description = txtDescripcion.Text.Trim(),
                Price = price,
                Stock = stock,
                Available = chkDisponible.IsChecked == true,
                CategoryId = categoryId
            });

            LoadProducts();
            ClearProductForm();
            MessageBox.Show("El producto se ha guardado correctamente.", "Guardado",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo guardar el producto.\n{ex.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnEliminarProducto_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedProductId == 0)
        {
            MessageBox.Show("Selecciona un producto para eliminar.", "Eliminar",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var answer = MessageBox.Show("¿Seguro que deseas eliminar este producto?",
            "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (answer == MessageBoxResult.Yes)
        {
            Database.DeleteProduct(_selectedProductId);
            LoadProducts();
            ClearProductForm();
        }
    }

    private void btnNuevaCategoria_Click(object sender, RoutedEventArgs e)
    {
        var name = AskForText("Nueva categoría", "Nombre de la categoría:");
        if (name is null) return;

        try
        {
            Database.SaveCategory(new Category { Name = name.Trim(), Description = "" });
            LoadCategories();
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo guardar la categoría.\n{ex.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnEditarCategoria_Click(object sender, RoutedEventArgs e)
    {
        if (lstCategorias.SelectedItem is not Category category)
        {
            MessageBox.Show("Selecciona una categoría para editar.", "Editar categoría",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var name = AskForText("Editar categoría", "Nombre de la categoría:", category.Name);
        if (name is null) return;

        try
        {
            category.Name = name.Trim();
            Database.SaveCategory(category);
            LoadCategories();
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo actualizar la categoría.\n{ex.Message}",
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void btnEliminarCategoria_Click(object sender, RoutedEventArgs e)
    {
        if (lstCategorias.SelectedItem is not Category category)
        {
            MessageBox.Show("Selecciona una categoría para eliminar.", "Eliminar categoría",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var answer = MessageBox.Show(
            $"¿Seguro que deseas eliminar la categoría «{category.Name}»?\nNo se puede eliminar si tiene productos asociados.",
            "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        if (answer != MessageBoxResult.Yes) return;

        try
        {
            Database.DeleteCategory(category.Id);
            LoadCategories();
            LoadProducts();
        }
        catch (Exception)
        {
            MessageBox.Show("No se puede eliminar esta categoría porque tiene productos asociados. "
                + "Mueve o elimina primero esos productos.", "Categoría en uso",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private static string? AskForText(string title, string prompt, string initialValue = "")
    {
        var dialog = new Window
        {
            Title = title,
            Width = 390,
            Height = 175,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Owner = Application.Current.MainWindow,
            Background = System.Windows.Media.Brushes.White
        };

        var panel = new StackPanel { Margin = new Thickness(14) };
        panel.Children.Add(new TextBlock { Text = prompt, Margin = new Thickness(3) });
        var input = new TextBox { Text = initialValue, Margin = new Thickness(3) };
        panel.Children.Add(input);

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        var ok = new Button { Content = "Aceptar", Width = 90, IsDefault = true };
        var cancel = new Button { Content = "Cancelar", Width = 90, IsCancel = true };
        ok.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(input.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.", title,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            dialog.DialogResult = true;
        };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        panel.Children.Add(buttons);
        dialog.Content = panel;
        return dialog.ShowDialog() == true ? input.Text : null;
    }
}
