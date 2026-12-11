
namespace ClockApp;

public partial class StopwatchPage : ContentPage
{
    public StopwatchPage()
    {
        InitializeComponent();

        var tapGesture = new TapGestureRecognizer();

        tapGesture.Tapped += (s, e) =>
        {
            StopwatchClock.ToggleStopwatch();
        };

        StopwatchClock.GestureRecognizers.Add(tapGesture);
    }

    private async void OnBackToClockClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
