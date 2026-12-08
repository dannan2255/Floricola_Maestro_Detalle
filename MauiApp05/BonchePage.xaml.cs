using MauiApp05.Data;
using MauiApp05.Models;

namespace MauiApp05;

public partial class BonchePage : ContentPage
{
    private Variedades variedadesDb;
    private Bonches bonchesDb;
    private List<Variedad> listaVariedades;
    private Caja cajaActual;
    private Bonche boncheActual;

    public BonchePage(Caja caja, Bonche bonche)
    {
        InitializeComponent();
        variedadesDb = new Variedades("floricola.db");
        bonchesDb = new Bonches("floricola.db");
        cajaActual = caja;
        boncheActual = bonche;

        listaVariedades = variedadesDb.Leer();
        VariedadPicker.ItemsSource = listaVariedades;

        if (boncheActual != null)
        {
            cmdEliminar.IsVisible = true;
            VariedadPicker.SelectedItem = listaVariedades.FirstOrDefault(v => v.Id == boncheActual.VariedadId);
            BloqueEntry.Text = boncheActual.Bloque;
            CosechadorEntry.Text = boncheActual.Cosechador;
            LongitudEntry.Text = boncheActual.LongitudCm.ToString();
            RechazadoSwitch.IsToggled = boncheActual.Rechazado;
            CausaRechazoEntry.Text = boncheActual.CausaRechazo;
            CausaRechazoLabel.IsVisible = boncheActual.Rechazado;
            CausaRechazoEntry.IsVisible = boncheActual.Rechazado;
            TallosLabel.Text = "Tallos: " + boncheActual.Tallos;
        }
        else if (listaVariedades.Count > 0)
        {
            VariedadPicker.SelectedIndex = 0;
        }
    }

    private void VariedadPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        Variedad v = (Variedad)VariedadPicker.SelectedItem;
        if (v != null)
        {
            RangoVariedadLabel.Text = $"Rango permitido ({v.Nombre}): {v.LongitudMinCm} - {v.LongitudMaxCm} cm";
        }
    }

    private void LongitudEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (double.TryParse(LongitudEntry.Text, out double longitud))
        {
            //25 tallos, 80cm o mas tienen 20
            int tallos = longitud >= 80 ? 20 : 25;
            TallosLabel.Text = "Tallos: " + tallos;
        }
    }

    private void RechazadoSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        CausaRechazoLabel.IsVisible = e.Value;
        CausaRechazoEntry.IsVisible = e.Value;
        if (!e.Value)
            CausaRechazoEntry.Text = "";
    }

    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (cajaActual.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Aviso", "La caja está cerrada.", "OK");
                return;
            }

            Variedad variedad = (Variedad)VariedadPicker.SelectedItem;
            if (variedad == null)
            {
                await DisplayAlertAsync("Aviso", "Seleccione una variedad.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(BloqueEntry.Text) || string.IsNullOrWhiteSpace(CosechadorEntry.Text))
            {
                await DisplayAlertAsync("Aviso", "Complete Bloque y Cosechador.", "OK");
                return;
            }

            double longitud = Convert.ToDouble(LongitudEntry.Text);

            if (longitud < variedad.LongitudMinCm || longitud > variedad.LongitudMaxCm)
            {
                await DisplayAlertAsync("Aviso", $"La longitud debe estar entre {variedad.LongitudMinCm} y {variedad.LongitudMaxCm} cm.", "OK");
                return;
            }

            bool rechazado = RechazadoSwitch.IsToggled;
            string causa = rechazado ? (CausaRechazoEntry.Text ?? "") : "";

            if (rechazado && string.IsNullOrWhiteSpace(causa))
            {
                await DisplayAlertAsync("Aviso", "Ingrese la causa de rechazo.", "OK");
                return;
            }

            //QB maximo 4, HB maximo 8; rechazados no cuentan
            if (!rechazado)
            {
                int maxBonches = cajaActual.TipoCaja == "HB" ? 8 : 4;
                int idActual = boncheActual != null ? boncheActual.Id : 0;
                int aceptados = bonchesDb.ContarAceptadosPorCaja(cajaActual.Id, idActual);

                if (aceptados >= maxBonches)
                {
                    await DisplayAlertAsync("Aviso", $"Una caja {cajaActual.TipoCaja} admite máximo {maxBonches} bonches aceptados.", "OK");
                    return;
                }
            }

            //25 tallos, o 20 si es mayor o igual a 80 cm
            int tallos = longitud >= 80 ? 20 : 25;

            if (boncheActual == null)
            {
                bonchesDb.Insertar(new Bonche
                {
                    CajaId = cajaActual.Id,
                    VariedadId = variedad.Id,
                    Bloque = BloqueEntry.Text ?? "",
                    Cosechador = CosechadorEntry.Text ?? "",
                    Tallos = tallos,
                    LongitudCm = longitud,
                    Rechazado = rechazado,
                    CausaRechazo = causa
                });
            }
            else
            {
                boncheActual.VariedadId = variedad.Id;
                boncheActual.Bloque = BloqueEntry.Text ?? "";
                boncheActual.Cosechador = CosechadorEntry.Text ?? "";
                boncheActual.Tallos = tallos;
                boncheActual.LongitudCm = longitud;
                boncheActual.Rechazado = rechazado;
                boncheActual.CausaRechazo = causa;
                bonchesDb.Actualizar(boncheActual);
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        if (boncheActual != null)
        {
            bonchesDb.Eliminar(boncheActual.Id);
            await Navigation.PopAsync();
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
