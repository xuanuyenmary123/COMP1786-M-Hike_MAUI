using M_HIke.Models;
using M_HIke.Services;

namespace M_HIke.Views;

public partial class AddHikePage : ContentPage
{
    private readonly DatabaseService _database;
    private Hike? _tempHike;

    public AddHikePage(DatabaseService database)
    {
        InitializeComponent();
        _database = database;
    }

    private async void Save_Clicked(object sender, EventArgs e)
    {
        // 1. Validation for all required fields
        if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtLocation.Text) ||
            string.IsNullOrWhiteSpace(txtLength.Text) ||
            pkDifficulty.SelectedIndex == -1)
        {
            await DisplayAlert("Validation Error",
                "Please fill in all required fields (Name, Location, Length, and Difficulty).",
                "OK");
            return;
        }

        // 2. Validate Length is a number
        if (!double.TryParse(txtLength.Text, out double length))
        {
            await DisplayAlert("Validation Error",
                "Length must be a valid number.",
                "OK");
            return;
        }

        // Create temporary Hike object for summary
        _tempHike = new Hike
        {
            Name = txtName.Text.Trim(),
            Location = txtLocation.Text.Trim(),
            Date = (DateTime)dpDate.Date,
            ParkingAvailable = swParking.IsToggled,
            Length = length,
            Difficulty = pkDifficulty.SelectedItem?.ToString() ?? "",
            Description = txtDescription.Text?.Trim() ?? "",
            EstimatedDuration = txtDuration.Text?.Trim() ?? "",
            Weather = txtWeather.Text?.Trim() ?? ""
        };

        // Show Custom Popup (Feature e)
        lblSummary.Text = _tempHike.GetSummary();
        popupOverlay.IsVisible = true;
    }

    private void CancelPopup_Clicked(object sender, EventArgs e)
    {
        popupOverlay.IsVisible = false;
        _tempHike = null;
    }

    private async void ConfirmSave_Clicked(object sender, EventArgs e)
    {
        if (_tempHike != null)
        {
            popupOverlay.IsVisible = false;

            // 4. Save to SQLite (Feature d)
            await _database.AddHikeAsync(_tempHike);

            await DisplayAlert("Success", "Hike saved successfully!", "OK");

            // Back to HomePage
            await Shell.Current.GoToAsync("..");
        }
    }
}