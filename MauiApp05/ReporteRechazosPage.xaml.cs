using MauiApp05.Data;
using MauiApp05.Models;

namespace MauiApp05;

public partial class ReporteRechazosPage : ContentPage
{
    private Bonches bonchesDb;

    public ReporteRechazosPage()
    {
        InitializeComponent();
        bonchesDb = new Bonches("floricola.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        List<Bonche> lista = bonchesDb.LeerRechazados();
        RechazosCollectionView.ItemsSource = lista;
        TotalRechazosLabel.Text = "Total rechazados: " + lista.Count;
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
