namespace KitRelay;
public sealed class App : Application
{
    private readonly MainPage main;
    public App(MainPage main,AppSettings settings){this.main=main;UserAppTheme=settings.Theme==1?AppTheme.Light:settings.Theme==2?AppTheme.Dark:AppTheme.Unspecified;}
    protected override Window CreateWindow(IActivationState? activationState)=>new(new NavigationPage(main));
}
