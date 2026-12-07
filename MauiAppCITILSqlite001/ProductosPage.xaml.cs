using MauiAppCITILSqlite001.Entidades;
using MauiAppCITILSqlite001.Persistencia;
using MauiAppCITILSqlite001.Utilidades;

namespace MauiAppCITILSqlite001;

/// <summary>Página DETALLE: alta, edición y baja de un producto.</summary>
public partial class ProductosPage : ContentPage
{
    private readonly Productos _productos;
    private readonly List<Categoria> _listaCategorias;
    private readonly Producto? _producto;            // null = modo nuevo registro

    public ProductosPage(Productos productos, Categorias categorias, Producto? producto, int? categoriaId)
    {
        InitializeComponent();

        _productos = productos;
        _producto = producto;
        _listaCategorias = categorias.Leer();
        pickerCategoria.ItemsSource = _listaCategorias;

        if (producto != null)
        {
            // modo edición
            lblModo.Text = $"Editar producto #{producto.Id}";
            txtNombre.Text = producto.Nombre;
            txtMarca.Text = producto.Marca;
            txtDescripcion.Text = producto.Descripcion;
            txtPrecio.Text = Lectura.PrecioATexto(producto.Precio);
            txtStock.Text = producto.Stock.ToString();
            cmdEliminar.IsVisible = true;
        }
        else
        {
            // modo nuevo registro
            lblModo.Text = "Nuevo producto";
            cmdEliminar.IsVisible = false;
        }

        // Deja seleccionada la categoría a la que pertenece (o desde la que se creó) el producto
        pickerCategoria.SelectedItem = _listaCategorias.FirstOrDefault(c => c.Id == categoriaId);
    }

    private async void cmdGuardar_Clicked(object? sender, EventArgs e)
    {
        string nombre = txtNombre.Text?.Trim() ?? "";

        if (nombre.Length == 0)
        {
            await DisplayAlertAsync("Dato requerido", "Ingrese el nombre del producto.", "OK");
            txtNombre.Focus();
            return;
        }
        if (pickerCategoria.SelectedItem is not Categoria categoria)
        {
            await DisplayAlertAsync("Dato requerido", "Seleccione la categoría del producto.", "OK");
            return;
        }
        if (!Lectura.TryPrecio(txtPrecio.Text, out double precio))
        {
            await DisplayAlertAsync("Dato inválido", "El precio debe ser un número mayor o igual a 0.", "OK");
            txtPrecio.Focus();
            return;
        }
        if (!Lectura.TryStock(txtStock.Text, out int stock))
        {
            await DisplayAlertAsync("Dato inválido", "El stock debe ser un número entero mayor o igual a 0.", "OK");
            txtStock.Focus();
            return;
        }

        string marca = txtMarca.Text?.Trim() ?? "";
        string descripcion = txtDescripcion.Text?.Trim() ?? "";

        try
        {
            if (_producto == null)
            {
                _productos.Crear(nombre, marca, descripcion, precio, stock, categoria.Id);
                await DisplayAlertAsync("Proceso Ok", "Producto insertado correctamente.", "OK");
            }
            else
            {
                bool ok = _productos.Actualizar(_producto.Id, nombre, marca, descripcion, precio, stock, categoria.Id);
                if (!ok)
                {
                    await DisplayAlertAsync("Error", "No se pudo actualizar el producto.", "OK");
                    return;
                }
                await DisplayAlertAsync("Proceso Ok", "Producto actualizado correctamente.", "OK");
            }
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object? sender, EventArgs e)
    {
        if (_producto == null) return;

        bool confirmado = await DisplayAlertAsync("Eliminar producto",
            $"¿Eliminar «{_producto.Nombre}»?", "Eliminar", "Cancelar");
        if (!confirmado) return;

        try
        {
            if (_productos.Eliminar(_producto.Id))
            {
                await DisplayAlertAsync("Proceso Ok", "Producto eliminado correctamente.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync("Error", "Producto no encontrado.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e) => await Navigation.PopAsync();
}
