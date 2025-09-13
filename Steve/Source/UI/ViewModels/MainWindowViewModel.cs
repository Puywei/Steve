using ReactiveUI;

namespace Steve.UI.ViewModels;

public class MainWindowViewModel : ReactiveObject
{
    public string Greeting
    {
        get => this.greeting;
        set => this.RaiseAndSetIfChanged(ref this.greeting, value);
    }

    private string greeting = "Hello, world!";

    public MainWindowViewModel() : base()
    {
        
    }

    public void ChangeGreeting()
    {
        this.Greeting = "Hello, Max";
    }
}