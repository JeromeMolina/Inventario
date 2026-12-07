using MauiAppCITILSqlite001.Entidades;
using MauiAppCITILSqlite001.Persistencia;

namespace MauiAppCITILSqlite001;

/// <summary>Página MAESTRO: categorías y, de la categoría elegida, sus productos (DETALLE).</summary>
public partial class CategoriasPage : ContentPage
{
    private static readonly string[] Iconos =
        { "🍎", "🥛", "🧼", "💻", "🧴", "🥤", "🛒", "📦", "🧰", "👕", "📚", "🎮" };

    private readonly Categorias _categorias;
    private readonly Productos _productos;

    private Categoria? _actual;                          // categoría seleccionada (null = modo "nueva")
    private List<Producto> _productosActuales = new();

    public CategoriasPage(Categorias categorias, Productos productos)
    {
        InitializeComponent();
        _categorias = categorias;
        _productos = productos;
        pickIcono.ItemsSource = Iconos;
        pickIcono.SelectedItem = "📦";
        ActualizarModo();
    }

    // Se recarga cada vez que la página aparece: así se ven los cambios hechos en ProductosPage
    protected override void OnAppearing()
    {
        base.OnAppearing();
        RecargarCategorias(_actual?.Id);
    }

    // ---------------------------------------------------------------- carga de datos

    private void RecargarCategorias(int? idSeleccionar)
    {
        try
        {
            var lista = _categorias.Leer();
            lstCategorias.ItemsSource = lista;

            int totalProductos = lista.Sum(c => c.NumProductos);
            double valorTotal = lista.Sum(c => c.ValorInventario);
            lblResumen.Text = $"{lista.Count} categorías · {totalProductos} productos";
            lblValorTotal.Text = $"Valor del inventario: $ {valorTotal:N2}";

            var seleccion = idSeleccionar == null ? null : lista.FirstOrDefault(c => c.Id == idSeleccionar);
            if (seleccion != null)
            {
                lstCategorias.SelectedItem = seleccion;   // dispara SelectionChanged -> carga formulario y productos
                MostrarCategoria(seleccion);
            }
            else
            {
                _actual = null;
                LimpiarFormulario();
            }
        }
        catch (Exception ex)
        {
            _ = DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void MostrarCategoria(Categoria categoria)
    {
        _actual = categoria;
        txtNombre.Text = categoria.Nombre;
        txtDescripcion.Text = categoria.Descripcion;
        pickIcono.SelectedItem = Iconos.Contains(categoria.Icono) ? categoria.Icono : "📦";
        _productosActuales = _productos.LeerPorCategoria(categoria.Id);
        ActualizarModo();
        MostrarProductos();
    }

    private void LimpiarFormulario()
    {
        txtNombre.Text = "";
        txtDescripcion.Text = "";
        pickIcono.SelectedItem = "📦";
        txtBuscar.Text = "";
        _productosActuales = new List<Producto>();
        ActualizarModo();
        MostrarProductos();
    }

    private void ActualizarModo()
    {
        lblModoCategoria.Text = _actual == null ? "Nueva categoría" : $"Editar categoría #{_actual.Id}";
        cmdEliminar.IsEnabled = _actual != null;
        cmdEliminar.Opacity = _actual != null ? 1 : 0.4;
    }

    private void MostrarProductos()
    {
        var filtro = txtBuscar.Text?.Trim() ?? "";
        IEnumerable<Producto> consulta = _productosActuales;
        if (filtro.Length > 0)
        {
            consulta = consulta.Where(p =>
                p.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                (p.Marca ?? "").Contains(filtro, StringComparison.OrdinalIgnoreCase));
        }
        var lista = consulta.ToList();

        BindableLayout.SetItemsSource(panelProductos, lista);
        lblProductosTitulo.Text = _actual == null ? "Productos" : $"Productos de {_actual.Nombre}";
        lblVacio.IsVisible = lista.Count == 0;
        lblVacio.Text = _actual == null
            ? "Seleccione una categoría para ver sus productos."
            : filtro.Length > 0
                ? "Ningún producto coincide con la búsqueda."
                : "Esta categoría aún no tiene productos.\nUse «＋ Producto» para agregar el primero.";
    }

    // ---------------------------------------------------------------- eventos

    private void lstCategorias_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Categoria categoria)
            MostrarCategoria(categoria);
    }

    private void cmdNueva_Clicked(object? sender, EventArgs e)
    {
        _actual = null;
        lstCategorias.SelectedItem = null;
        LimpiarFormulario();
        txtNombre.Focus();
    }

    private async void cmdGuardar_Clicked(object? sender, EventArgs e)
    {
        string nombre = txtNombre.Text?.Trim() ?? "";
        string descripcion = txtDescripcion.Text?.Trim() ?? "";
        string icono = pickIcono.SelectedItem as string ?? "📦";

        if (nombre.Length == 0)
        {
            await DisplayAlertAsync("Dato requerido", "Ingrese el nombre de la categoría.", "OK");
            txtNombre.Focus();
            return;
        }

        try
        {
            int id;
            if (_actual == null)
            {
                id = _categorias.Crear(nombre, descripcion, icono).Id;
                await DisplayAlertAsync("Proceso Ok", "Categoría creada correctamente.", "OK");
            }
            else
            {
                id = _actual.Id;
                if (!_categorias.Actualizar(id, nombre, descripcion, icono))
                {
                    await DisplayAlertAsync("Error", "Categoría no encontrada.", "OK");
                    return;
                }
                await DisplayAlertAsync("Proceso Ok", "Categoría actualizada correctamente.", "OK");
            }
            RecargarCategorias(id);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object? sender, EventArgs e)
    {
        if (_actual == null) return;

        string aviso = _actual.NumProductos > 0
            ? $"Se eliminará «{_actual.Nombre}» y también sus {_actual.NumProductos} producto(s). ¿Continuar?"
            : $"Se eliminará «{_actual.Nombre}». ¿Continuar?";

        bool confirmado = await DisplayAlertAsync("Eliminar categoría", aviso, "Eliminar", "Cancelar");
        if (!confirmado) return;

        try
        {
            if (_categorias.Eliminar(_actual.Id))
            {
                _actual = null;
                lstCategorias.SelectedItem = null;
                RecargarCategorias(null);
                await DisplayAlertAsync("Proceso Ok", "Categoría eliminada correctamente.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Error", "Categoría no encontrada.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void txtBuscar_TextChanged(object? sender, TextChangedEventArgs e) => MostrarProductos();

    private async void Producto_Tapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: Producto producto })
            await Navigation.PushAsync(new ProductosPage(_productos, _categorias, producto, producto.CategoriaId));
    }

    private async void cmdNuevoProducto_Clicked(object? sender, EventArgs e)
    {
        if (_actual == null)
        {
            await DisplayAlertAsync("Seleccione una categoría",
                "Elija (o cree y guarde) una categoría antes de agregar productos.", "OK");
            return;
        }
        await Navigation.PushAsync(new ProductosPage(_productos, _categorias, null, _actual.Id));
    }
}
