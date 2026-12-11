
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System.Diagnostics;

namespace ClockApp.Components;

public class StopwatchControl : ContentView
{
    private readonly Stopwatch _stopwatch = new();
    private readonly StopwatchDrawable _drawable = new();
    private readonly GraphicsView _display;
    private bool _isRunning;

    public StopwatchControl()
    {
        _display = new GraphicsView
        {
            Drawable = _drawable,
            HeightRequest = 100,
            WidthRequest = 300
        };

        var startButton = new Button
        {
            Text = "Старт"
        };
        startButton.Clicked += StartStopwatch;

        var pauseButton = new Button
        {
            Text = "Пауза"
        };
        pauseButton.Clicked += PauseStopwatch;

        var resetButton = new Button
        {
            Text = "Сброс"
        };
        resetButton.Clicked += ResetStopwatch;

        Content = new VerticalStackLayout
        {
            Spacing = 10,
            HorizontalOptions = LayoutOptions.Center,
            Children =
            {
                new AnalogClock
                {
                    WidthRequest = 300,
                    HeightRequest = 300
                },

                new Label
                {
                    Text = "СЕКУНДОМЕР",
                    FontSize = 22,
                    TextColor = Colors.White,
                    HorizontalOptions = LayoutOptions.Center
                },

                _display,

                new HorizontalStackLayout
                {
                    Spacing = 10,
                    HorizontalOptions = LayoutOptions.Center,
                    Children =
                    {
                        startButton,
                        pauseButton,
                        resetButton
                    }
                }
            }
        };

        _display.Invalidate();
    }

    private void StartStopwatch(object? sender, EventArgs e)
    {
        if (_isRunning)
            return;

        _isRunning = true;
        _stopwatch.Start();

        Dispatcher.StartTimer(
            TimeSpan.FromMilliseconds(10),
            () =>
            {
                if (!_isRunning)
                    return false;

                _drawable.Elapsed = _stopwatch.Elapsed;
                _display.Invalidate();

                return true;
            });
    }

    private void PauseStopwatch(object? sender, EventArgs e)
    {
        _stopwatch.Stop();
        _isRunning = false;
    }

    private void ResetStopwatch(object? sender, EventArgs e)
    {
        _stopwatch.Reset();
        _drawable.Elapsed = TimeSpan.Zero;
        _display.Invalidate();
    }
}

public class StopwatchDrawable : IDrawable
{
    public TimeSpan Elapsed { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        canvas.FontColor = Colors.Black;
        canvas.FontSize = 36;

        string time = Elapsed.ToString(@"hh\:mm\:ss\.ff");

        canvas.DrawString(
            time,
            dirtyRect.X,
            dirtyRect.Y,
            dirtyRect.Width,
            dirtyRect.Height,
            HorizontalAlignment.Center,
            VerticalAlignment.Center);
    }
}
