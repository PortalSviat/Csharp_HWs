using System;

public class GameTimer
{
    public int seconds;
    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0)
        {
            return;
        }

        seconds--;

        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

public class Program
{
    public static void Main()
    {
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += ShowTimeUp;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }

    static void ShowTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }
}
