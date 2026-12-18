
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using MauiColor = Microsoft.Maui.Graphics.Color;
using System.Diagnostics;

namespace ClockApp.Components;

public class AnalogClock : GraphicsView
{
    private readonly ClockDrawable _clockDrawable;
    private readonly Stopwatch _stopwatch = new();

    private bool _isStopwatch;
    private bool _isRunning;

    public AnalogClock()
    {
        _clockDrawable = new ClockDrawable();
        Drawable = _clockDrawable;

        HeightRequest = 300;
        WidthRequest = 300;

        StartClock();
    }

    // Переключение между обычными часами и секундомером
    public bool IsStopwatch
    {
        get => _isStopwatch;
        set
        {
            _isStopwatch = value;
            _stopwatch.Reset();
            _isRunning = false;
            InvalidateClock();
        }
    }

    // Запуск и остановка секундомера
    public void ToggleStopwatch()
    {
        if (!IsStopwatch)
            return;

        if (_isRunning)
        {
            _stopwatch.Stop();
            _isRunning = false;
        }
        else
        {
            _stopwatch.Start();
            _isRunning = true;
        }

        InvalidateClock();
    }

    // Сброс секундомера
    public void ResetStopwatch()
    {
        if (!IsStopwatch)
            return;

        _stopwatch.Reset();
        _isRunning = false;
        InvalidateClock();
    }

    private void StartClock()
    {
        Dispatcher.StartTimer(
            TimeSpan.FromSeconds(1),
            () =>
            {
                InvalidateClock();
                return true;
            });
    }

    private void InvalidateClock()
    {
        _clockDrawable.Time = DateTime.Now;
        _clockDrawable.Elapsed = _stopwatch.Elapsed;
        _clockDrawable.IsStopwatch = IsStopwatch;

        base.Invalidate();
    }

    public void StartStopwatch()
    {
        if (_isStopwatch && !_stopwatch.IsRunning)
        {
            _stopwatch.Start();
        }
    }

    public void StopStopwatch()
    {
        if (_isStopwatch)
        {
            _stopwatch.Stop();
        }
    }
}

public class ClockDrawable : IDrawable
{
    public DateTime Time { get; set; } = DateTime.Now;
    public TimeSpan Elapsed { get; set; }
    public bool IsStopwatch { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float size = Math.Min(dirtyRect.Width, dirtyRect.Height);
        float centerX = dirtyRect.Center.X;
        float centerY = dirtyRect.Center.Y;
        float radius = size / 2 - 10;

        canvas.FillColor = Colors.White;
        canvas.FillCircle(centerX, centerY, radius);

        canvas.StrokeColor = Colors.Black;
        canvas.StrokeSize = 4;
        canvas.DrawCircle(centerX, centerY, radius);

        // Деления циферблата
        for (int i = 0; i < 60; i++)
        {
            double angle = i * Math.PI / 30 - Math.PI / 2;

            float outerX = centerX + radius * (float)Math.Cos(angle);
            float outerY = centerY + radius * (float)Math.Sin(angle);

            float innerRadius = i % 5 == 0
                ? radius * 0.82f
                : radius * 0.91f;

            float innerX = centerX + innerRadius * (float)Math.Cos(angle);
            float innerY = centerY + innerRadius * (float)Math.Sin(angle);

            canvas.StrokeSize = i % 5 == 0 ? 3 : 1;
            canvas.DrawLine(innerX, innerY, outerX, outerY);
        }

        if (IsStopwatch)
        {
            DrawStopwatch(canvas, centerX, centerY, radius);
        }
        else
        {
            DrawRegularClock(canvas, centerX, centerY, radius);
        }

        canvas.FillColor = Colors.Black;
        canvas.FillCircle(centerX, centerY, 6);
    }

    private void DrawRegularClock(
        ICanvas canvas,
        float centerX,
        float centerY,
        float radius)
    {
        double seconds = Time.Second;
        double minutes = Time.Minute + seconds / 60;
        double hours = (Time.Hour % 12) + minutes / 60;

        DrawHand(canvas, centerX, centerY, radius * 0.5f,
            hours * Math.PI / 6, 6, Colors.Black);

        DrawHand(canvas, centerX, centerY, radius * 0.72f,
            minutes * Math.PI / 30, 4, Colors.Black);

        DrawHand(canvas, centerX, centerY, radius * 0.82f,
            seconds * Math.PI / 30, 2, Colors.Red);
    }

    private void DrawStopwatch(
        ICanvas canvas,
        float centerX,
        float centerY,
        float radius)
    {
        // Основная стрелка: секунды
        double totalSeconds = Elapsed.TotalSeconds;
        double seconds = totalSeconds % 60;

        DrawHand(canvas, centerX, centerY, radius * 0.82f,
            seconds * Math.PI / 30, 2, Colors.Red);

        // Дополнительная стрелка: минуты
        double minutes = (totalSeconds / 60) % 60;

        DrawHand(canvas, centerX, centerY, radius * 0.55f,
            minutes * Math.PI / 30, 4, Colors.Black);
    }

    private static void DrawHand(
        ICanvas canvas,
        float centerX,
        float centerY,
        float length,
        double angle,
        float thickness,
        MauiColor color)
    {
        float x = centerX + length * (float)Math.Sin(angle);
        float y = centerY - length * (float)Math.Cos(angle);

        canvas.StrokeColor = color;
        canvas.StrokeSize = thickness;
        canvas.DrawLine(centerX, centerY, x, y);
    }
}
