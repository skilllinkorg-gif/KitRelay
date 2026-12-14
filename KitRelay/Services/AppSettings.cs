namespace KitRelay;
public sealed class AppSettings
{
    public bool Active {get=>Preferences.Default.Get("active-only",false);set=>Preferences.Default.Set("active-only",value);}
    public int Sort {get=>Math.Clamp(Preferences.Default.Get("sort-v2",0),0,3);set=>Preferences.Default.Set("sort-v2",value);}
    public int Days {get=>Math.Clamp(Preferences.Default.Get("days-v2",3),1,30);set=>Preferences.Default.Set("days-v2",value);}
    public int Theme {get=>Math.Clamp(Preferences.Default.Get("theme-v2",0),0,2);set=>Preferences.Default.Set("theme-v2",value);}
    public void ApplyTheme(){if(Application.Current is { } app) app.UserAppTheme=Theme==1?AppTheme.Light:Theme==2?AppTheme.Dark:AppTheme.Unspecified;}
}
