using Microsoft.Data.Sqlite;
using Proyecto_Final_UD2_KarolSerranoMartín.Data;
using Proyecto_Final_UD2_KarolSerranoMartín.Models;
using System.Windows;
using System.Windows.Controls;

namespace Proyecto_Final_UD2_KarolSerranoMartín;

public partial class MainWindow : Window
{
    // Evita que los eventos de los controles se disparen mientras se recargan las listas
    private bool _cargando;

    public MainWindow()
    {
        InitializeComponent();

        try
        {
            // Crear la BD si no existe y cargar los datos iniciales en pantalla
            Database.Initialize();
            CargarListaCategorias();
            CargarFiltroCategorias();
            CargarProductos();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo abrir la base de datos: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ───────────── CARGA DE DATOS ─────────────

    // Lista de categorías de la izquierda (con búsqueda por nombre)
    private void CargarListaCategorias()
    {
        var seleccionada = lstCategorias.SelectedValue;

        _cargando = true;
        lstCategorias.ItemsSource = Database.GetCategories(txtBuscarCategoria.Text.Trim());
        lstCategorias.SelectedValue = seleccionada;
        _cargando = false;
    }

    // Desplegable de filtro: "Todas las categorías" + las categorías de la BD
    private void CargarFiltroCategorias()
    {
        var filtroActual = ObtenerCategoriaFiltro() ?? 0;

        _cargando = true;
        var categorias = Database.GetCategories();
        categorias.Insert(0, new Category { Id = 0, Name = "Todas las categorías", Description = "" });
        cmbFiltroCategoria.ItemsSource = categorias;
        cmbFiltroCategoria.SelectedValue = filtroActual;
        if (cmbFiltroCategoria.SelectedItem is null)
            cmbFiltroCategoria.SelectedIndex = 0;
        _cargando = false;
    }

    // Cargar productos filtrados por texto de búsqueda y categoría seleccionada
    private void CargarProductos()
    {
        dgProductos.ItemsSource = Database.GetProducts(txtBuscarProducto.Text.Trim(), ObtenerCategoriaFiltro());
    }

    // Devuelve el Id de la categoría del filtro, o null si está en "Todas las categorías"
    private int? ObtenerCategoriaFiltro()
    {
        return cmbFiltroCategoria.SelectedValue is int id && id != 0 ? id : null;
    }

    // ───────────── BÚSQUEDA Y FILTROS ─────────────

    private void txtBuscarCategoria_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_cargando) return;
        CargarListaCategorias();
    }

    private void txtBuscarProducto_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_cargando) return;
        CargarProductos();
    }

    // Al elegir una categoría en la lista, se filtran los productos por ella
    private void lstCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_cargando || lstCategorias.SelectedItem is not Category categoria) return;

        _cargando = true;
        cmbFiltroCategoria.SelectedValue = categoria.Id;
        _cargando = false;

        CargarProductos();
    }

    // Al cambiar el desplegable, se sincroniza la lista y se recargan los productos
    private void cmbFiltroCategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_cargando) return;

        _cargando = true;
        lstCategorias.SelectedValue = ObtenerCategoriaFiltro();
        _cargando = false;

        CargarProductos();
    }

    // ───────────── CATEGORÍAS (CRUD) ─────────────

    private void btnNuevaCategoria_Click(object sender, RoutedEventArgs e)
    {
        AbrirVentanaCategoria(null);
    }

    private void btnEditarCategoria_Click(object sender, RoutedEventArgs e)
    {
        if (lstCategorias.SelectedItem is not Category seleccionada)
        {
            MessageBox.Show("Selecciona una categoría de la lista.", "Editar categoría",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        AbrirVentanaCategoria(seleccionada);
    }

    // Abre la ventana emergente de categoría (nueva si categoria es null) y guarda el resultado
    private void AbrirVentanaCategoria(Category? categoria)
    {
        var ventana = new CategoriaWindow(categoria) { Owner = this };
        if (ventana.ShowDialog() != true) return;

        try
        {
            Database.SaveCategory(ventana.Categoria);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            // Código 19 = restricción incumplida (el nombre es UNIQUE)
            MessageBox.Show("Ya existe una categoría con ese nombre.", "Categoría duplicada",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo guardar la categoría: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        CargarListaCategorias();
        CargarFiltroCategorias();
        CargarProductos();
    }

    private void btnEliminarCategoria_Click(object sender, RoutedEventArgs e)
    {
        if (lstCategorias.SelectedItem is not Category seleccionada)
        {
            MessageBox.Show("Selecciona una categoría de la lista.", "Eliminar categoría",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var respuesta = MessageBox.Show($"¿Eliminar la categoría \"{seleccionada.Name}\"?", "Confirmar eliminación",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (respuesta != MessageBoxResult.Yes) return;

        try
        {
            Database.DeleteCategory(seleccionada.Id);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            // La clave foránea (ON DELETE RESTRICT) impide borrar categorías con productos
            MessageBox.Show("No se puede eliminar una categoría que tiene productos.\nElimina o cambia antes sus productos.",
                "Categoría con productos", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo eliminar la categoría: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        CargarListaCategorias();
        CargarFiltroCategorias();
        CargarProductos();
    }

    // ───────────── PRODUCTOS (CRUD) ─────────────

    private void btnNuevoProducto_Click(object sender, RoutedEventArgs e)
    {
        AbrirVentanaProducto(null);
    }

    private void btnEditarProducto_Click(object sender, RoutedEventArgs e)
    {
        if (dgProductos.SelectedItem is not Product seleccionado)
        {
            MessageBox.Show("Selecciona un producto de la tabla.", "Editar producto",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        AbrirVentanaProducto(seleccionado);
    }

    // Abre la ventana emergente de producto (nuevo si producto es null) y guarda el resultado
    private void AbrirVentanaProducto(Product? producto)
    {
        var categorias = Database.GetCategories();
        if (categorias.Count == 0)
        {
            MessageBox.Show("Crea primero una categoría para poder añadir productos.", "Sin categorías",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var ventana = new ProductoWindow(categorias, producto) { Owner = this };
        if (ventana.ShowDialog() != true) return;

        try
        {
            Database.SaveProduct(ventana.Producto);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo guardar el producto: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        CargarProductos();
    }

    private void btnEliminarProducto_Click(object sender, RoutedEventArgs e)
    {
        if (dgProductos.SelectedItem is not Product seleccionado)
        {
            MessageBox.Show("Selecciona un producto de la tabla.", "Eliminar producto",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var respuesta = MessageBox.Show($"¿Eliminar el producto \"{seleccionado.Name}\"?", "Confirmar eliminación",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (respuesta != MessageBoxResult.Yes) return;

        try
        {
            Database.DeleteProduct(seleccionado.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo eliminar el producto: {ex.Message}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        CargarProductos();
    }
}
