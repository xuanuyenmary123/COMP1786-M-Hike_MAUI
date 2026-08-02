using M_HIke.Models;
using M_HIke.Services;

namespace M_HIke.Views;

public partial class HomePage : ContentPage
{
    private readonly DatabaseService _database;

    public HomePage(DatabaseService database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Reload list to ensure the latest data is shown (ordered by ID descending in service)
        cvHikes.ItemsSource = await _database.GetAllHikesAsync();
    }

    // btn Add 
    private async void btnAdd_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddHikePage));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var hike = (Hike)button.BindingContext;

        if (hike == null) return;

        await Shell.Current.GoToAsync($"{nameof(EditHikePage)}?id={hike.Id}");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var hike = (Hike)button.BindingContext;

        if (hike == null) return;

        bool ok = await DisplayAlert("Confirm Delete",
            $"Are you sure you want to delete '{hike.Name}'?",
            "Yes, Delete",
            "Cancel");

        if (!ok) return;

        await _database.DeleteHikeAsync(hike);

        // Refresh list
        cvHikes.ItemsSource = await _database.GetAllHikesAsync();
    }

    private async void ResetDb_Clicked(object sender, EventArgs e)
    {
        bool ok = await DisplayAlert("Confirm Reset",
            "Are you sure you want to delete ALL hikes? This action cannot be undone.",
            "Yes, Reset",
            "Cancel");

        if (!ok) return;

        await _database.ResetDatabaseAsync();

        // Refresh UI
        cvHikes.ItemsSource = await _database.GetAllHikesAsync();

        await DisplayAlert("Success", "Database has been reset.", "OK");
    }
}