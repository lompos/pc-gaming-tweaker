using System.Windows.Threading;

namespace GamingTweaker.Tests.Fakes;

/// <summary>Ein gemeinsamer Oberflächen-Thread, denn WPF erlaubt nur eine Application je Prozess.</summary>
public static class UiThread
{
    private static readonly Lazy<Dispatcher> Ui = new(() =>
    {
        var ready = new TaskCompletionSource<Dispatcher>();
        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
            new App().InitializeComponent();
            ready.SetResult(Dispatcher.CurrentDispatcher);
            Dispatcher.Run();
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return ready.Task.Result;
    });

    public static Task Run(Func<Task> test) => Ui.Value.InvokeAsync(test).Task.Unwrap().WaitAsync(TimeSpan.FromSeconds(120));

    /// <summary>Wartet, bis eine Bedingung gilt, ohne den Oberflächen-Thread zu blockieren.</summary>
    public static async Task Until(Func<bool> condition)
    {
        for (var i = 0; i < 6000; i++)
        {
            if (condition()) return;
            await Task.Delay(10);
        }
        throw new TimeoutException("Die Oberfläche hat den erwarteten Zustand nicht erreicht.");
    }
}
