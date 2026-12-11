namespace ClockApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OpenStopwatch(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new StopwatchPage());
        }
    }
}
