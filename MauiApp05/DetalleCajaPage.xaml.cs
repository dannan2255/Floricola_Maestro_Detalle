using MauiApp05.Data;
using MauiApp05.Models;

namespace MauiApp05;

public partial class DetalleCajaPage : ContentPage
{
    private Cajas cajas;
    private Bonches bonches;
    private Caja cajaActual;

    public DetalleCajaPage(Caja caja)
    {
        InitializeComponent();
        cajas = new Cajas("floricola.db");
        bonches = new Bonches("floricola.db");
        cajaActual = caja;

        if (cajaActual != null)
        {
            ClienteEntry.Text = cajaActual.Cliente;
            CodigoEtiquetaEntry.Text = cajaActual.CodigoEtiqueta;
            TipoCajaPicker.SelectedItem = cajaActual.TipoCaja;
        }
        else
        {
            TipoCajaPicker.SelectedItem = "QB";
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (cajaActual != null && cajaActual.Id > 0)
        {
            cajaActual = cajas.LeerPorId(cajaActual.Id);
        }

        ActualizarPantalla();
    }

    private void ActualizarPantalla()
    {
        bool existe = cajaActual != null && cajaActual.Id > 0;
        bool cerrada = cajaActual != null && cajaActual.Estado == "Cerrada";

        //caja cerrada no se puede editar
        ClienteEntry.IsEnabled = !cerrada;
        CodigoEtiquetaEntry.IsEnabled = !cerrada;
        TipoCajaPicker.IsEnabled = !cerrada;
        cmdGuardarCaja.IsEnabled = !cerrada;
        cmdNuevoBonche.IsEnabled = existe && !cerrada;

        cmdCerrarCaja.IsVisible = existe && !cerrada;
        cmdReabrirCaja.IsVisible = existe && cerrada;
        cmdEliminarCaja.IsVisible = existe && !cerrada;

        if (cajaActual != null)
        {
            EstadoLabel.Text = "Estado: " + cajaActual.Estado;
            if (cerrada)
                FechaCierreLabel.Text = "Fecha cierre: " + cajaActual.FechaCierre;
            else if (!string.IsNullOrWhiteSpace(cajaActual.MotivoReapertura))
                FechaCierreLabel.Text = "Motivo reapertura: " + cajaActual.MotivoReapertura;
            else
                FechaCierreLabel.Text = "";
        }
        else
        {
            EstadoLabel.Text = "Estado: Armando (Nueva)";
            FechaCierreLabel.Text = "";
        }

        if (existe)
        {
            List<Bonche> lista = bonches.LeerPorCajaId(cajaActual.Id);
            BonchesCollectionView.ItemsSource = lista;

            int maxBonches = cajaActual.TipoCaja == "HB" ? 8 : 4;
            int aceptados = lista.Count(b => !b.Rechazado);
            int rechazados = lista.Count(b => b.Rechazado);
            int totalTallos = lista.Where(b => !b.Rechazado).Sum(b => b.Tallos);
            int variedadesDistintas = lista.Where(b => !b.Rechazado).Select(b => b.VariedadId).Distinct().Count();

            BonchesResumenLabel.Text = $"Bonches aceptados: {aceptados} / {maxBonches} (Rechazados: {rechazados})";
            TallosResumenLabel.Text = $"Total tallos: {totalTallos}";
            VariedadesResumenLabel.Text = $"Variedades distintas: {variedadesDistintas}";
        }
        else
        {
            BonchesCollectionView.ItemsSource = null;
            BonchesResumenLabel.Text = "Bonches aceptados: 0";
            TallosResumenLabel.Text = "Total tallos: 0";
            VariedadesResumenLabel.Text = "Variedades distintas: 0";
        }
    }

    private async void cmdGuardarCaja_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (cajaActual != null && cajaActual.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Aviso", "Una caja cerrada no puede editarse.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ClienteEntry.Text) || string.IsNullOrWhiteSpace(CodigoEtiquetaEntry.Text))
            {
                await DisplayAlertAsync("Aviso", "Complete Cliente y Código de Etiqueta.", "OK");
                return;
            }

            string tipo = TipoCajaPicker.SelectedItem?.ToString() ?? "QB";

            if (cajaActual == null)
            {
                cajaActual = cajas.Insertar(new Caja
                {
                    Cliente = ClienteEntry.Text,
                    CodigoEtiqueta = CodigoEtiquetaEntry.Text,
                    TipoCaja = tipo,
                    Estado = "Armando",
                    FechaCierre = "",
                    MotivoReapertura = ""
                });
                await DisplayAlertAsync("Éxito", "Caja creada.", "OK");
            }
            else
            {
                int maxNuevo = tipo == "HB" ? 8 : 4;
                int aceptados = bonches.ContarAceptadosPorCaja(cajaActual.Id);
                if (aceptados > maxNuevo)
                {
                    await DisplayAlertAsync("Aviso", $"No puede cambiar a {tipo} porque ya tiene {aceptados} bonches aceptados.", "OK");
                    return;
                }

                cajaActual.Cliente = ClienteEntry.Text;
                cajaActual.CodigoEtiqueta = CodigoEtiquetaEntry.Text;
                cajaActual.TipoCaja = tipo;
                cajas.Actualizar(cajaActual);
                await DisplayAlertAsync("Exito", "Caja actualizada.", "OK");
            }

            ActualizarPantalla();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdCerrarCaja_Clicked(object sender, EventArgs e)
    {
        List<Bonche> lista = bonches.LeerPorCajaId(cajaActual.Id);
        int aceptados = lista.Count(b => !b.Rechazado);

        //no cerrar caja vacía ni solo con rechazados
        if (lista.Count == 0)
        {
            await DisplayAlertAsync("Aviso", "No se puede cerrar una caja vacía.", "OK");
            return;
        }

        if (aceptados == 0)
        {
            await DisplayAlertAsync("Aviso", "No se puede cerrar una caja solamente de bonches rechazados.", "OK");
            return;
        }

        cajaActual.Estado = "Cerrada";
        cajaActual.FechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        cajas.Actualizar(cajaActual);
        ActualizarPantalla();
        await DisplayAlertAsync("Éxito", "Caja cerrada.", "OK");
    }

    private async void cmdReabrirCaja_Clicked(object sender, EventArgs e)
    {
        // reabrir con un motivo
        string motivo = await DisplayPromptAsync("Reabrir Caja", "Ingrese el motivo de reapertura:");

        if (string.IsNullOrWhiteSpace(motivo))
        {
            await DisplayAlertAsync("Aviso", "El motivo es obligatorio para reabrir la caja.", "OK");
            return;
        }

        cajaActual.Estado = "Armando";
        cajaActual.FechaCierre = "";
        cajaActual.MotivoReapertura = motivo;
        cajas.Actualizar(cajaActual);
        ActualizarPantalla();
        await DisplayAlertAsync("Éxito", "Caja reabierta.", "OK");
    }

    private async void cmdEliminarCaja_Clicked(object sender, EventArgs e)
    {
        bonches.EliminarPorCajaId(cajaActual.Id);
        cajas.Eliminar(cajaActual.Id);
        await Navigation.PopAsync();
    }

    private void cmdNuevoBonche_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new BonchePage(cajaActual, null));
    }

    private async void BonchesCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Bonche boncheSeleccionado = (Bonche)e.CurrentSelection.FirstOrDefault();

        if (boncheSeleccionado != null)
        {
            BonchesCollectionView.SelectedItem = null;

            if (cajaActual.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Aviso", "La caja está cerrada. Reabrela para editar bonches.", "OK");
                return;
            }

            await Navigation.PushAsync(new BonchePage(cajaActual, boncheSeleccionado));
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
