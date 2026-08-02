using M_HIke.Models;
using M_HIke.Services;

namespace M_HIke.Views;

[QueryProperty(nameof(HikeId), "id")]
public partial class EditHikePage : ContentPage
{
    private readonly DatabaseService _database;
    private int hikeId;
    private bool _isDeleting = false;
    private Hike? _pendingHike;

    public int HikeId
    {
        get => hikeId;
        set
        {
            hikeId = value;
            _ = LoadHikeAsync();
        }
    }

    public EditHikePage(DatabaseService database)
    {
        InitializeComponent();
        _database = database;
    }

    private async void Update_Clicked(object sender, EventArgs e)
    {
        // 1. Validation for required fields
        if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtLocation.Text) ||
            string.IsNullOrWhiteSpace(txtLength.Text) ||
            pkDifficulty.SelectedIndex == -1)
        {
            await DisplayAlert("Validation Error", "Please fill in all required fields.", "OK");
            return;
        }

        // 2. Validate Length is a number
        if (!double.TryParse(txtLength.Text, out double length))
        {
            await DisplayAlert("Validation Error", "Length must be a valid number.", "OK");
            return;
        }

        _pendingHike = new Hike
        {
            Id = hikeId,
            Name = txtName.Text.Trim(),
            Location = txtLocation.Text.Trim(),
            Date = (DateTime)dpDate.Date,
            ParkingAvailable = swParking.IsToggled,
            Length = length,
            Difficulty = pkDifficulty.SelectedItem?.ToString() ?? "",
            EstimatedDuration = txtDuration.Text?.Trim() ?? "",
            Description = txtDescription.Text?.Trim() ?? "",
            Weather = txtWeather.Text?.Trim() ?? ""
        };

        _isDeleting = false;
        lblPopupTitle.Text = "Update Hike";
        lblSummary.Text = _pendingHike.GetSummary();
        btnConfirm.BackgroundColor = (Color)Application.Current.Resources["Primary"];
        popupOverlay.IsVisible = true;
    }

    private async Task LoadHikeAsync()
    {
        if (hikeId <= 0)
            return;

        var hike = await _database.GetHikeByIdAsync(hikeId);
        if (hike == null)
            return;

        txtName.Text = hike.Name;
        txtLocation.Text = hike.Location;
        dpDate.Date = hike.Date;
        swParking.IsToggled = hike.ParkingAvailable;
        txtLength.Text = hike.Length.ToString();
        txtDuration.Text = hike.EstimatedDuration;
        txtDescription.Text = hike.Description;
        txtWeather.Text = hike.Weather;

        // Set difficulty index
        var diff = hike.Difficulty;
        if (string.IsNullOrEmpty(diff))
        {
            pkDifficulty.SelectedIndex = -1;
        }
        else
        {
            var items = pkDifficulty.Items;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Equals(diff, StringComparison.OrdinalIgnoreCase))
                {
                    pkDifficulty.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private void Delete_Clicked(object sender, EventArgs e)
    {
        _isDeleting = true;
        lblPopupTitle.Text = "Delete Hike";
        lblSummary.Text = $"Are you sure you want to delete '{txtName.Text}'?";
        btnConfirm.BackgroundColor = Color.FromArgb("#C62828");
        popupOverlay.IsVisible = true;
    }

    private void CancelPopup_Clicked(object sender, EventArgs e)
    {
        popupOverlay.IsVisible = false;
    }

    private async void ConfirmAction_Clicked(object sender, EventArgs e)
    {
        popupOverlay.IsVisible = false;

        if (_isDeleting)
        {
            var hike = await _database.GetHikeByIdAsync(hikeId);
            if (hike != null)
            {
                await _database.DeleteHikeAsync(hike);
                await DisplayAlert("Deleted", "Hike has been removed.", "OK");
            }
        }
        else if (_pendingHike != null)
        {
            await _database.UpdateHikeAsync(_pendingHike);
            await DisplayAlert("Success", "Hike updated successfully.", "OK");
        }

        await Shell.Current.GoToAsync("..");
    }
}