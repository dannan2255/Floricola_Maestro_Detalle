using MauiApp05.Data;
using MauiApp05.Models;

namespace MauiApp05;

public partial class ListaCajasPage : ContentPage
{
    private Cajas cajas;
    private Variedades variedades;

    public ListaCajasPage()
    {
        InitializeComponent();
        variedades = new Variedades("floricola.db");
        cajas = new Cajas("floricola.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CajasCollectionView.ItemsSource = cajas.Leer();
    }

    private void cmdNuevaCaja_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new DetalleCajaPage(null));
    }

    private void cmdReporteRechazos_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ReporteRechazosPage());
    }

    private void CajasCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Caja cajaSeleccionada = (Caja)e.CurrentSelection.FirstOrDefault();

        if (cajaSeleccionada != null)
        {
            CajasCollectionView.SelectedItem = null;
            Navigation.PushAsync(new DetalleCajaPage(cajaSeleccionada));
        }
    }
}
