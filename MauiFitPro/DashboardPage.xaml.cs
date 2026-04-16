namespace MauiFitPro.Pages;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    private async void GoHome(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("DashboardPage");
    }

    private async void GoWorkouts(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("WorkoutsPage");
    }

    private async void GoSchedule(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SchedulePage");
    }

    private async void GoProgress(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProgressPage");
    }

    private async void GoProfile(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("ProfilePage");
    }
}