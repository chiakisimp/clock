
namespace ClockApp;

public partial class StopwatchPage : ContentPage
{
    public StopwatchPage()
    {
        InitializeComponent();
    }

    private async void OnBackToClockClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void OnStartClicked(object sender, EventArgs e)
    {
        StopwatchClock.StartStopwatch();
    }

    private void OnStopClicked(object sender, EventArgs e)
    {
        StopwatchClock.StopStopwatch();
    }

    private void OnResetClicked(object sender, EventArgs e)
    {
        StopwatchClock.ResetStopwatch();
    }
}
