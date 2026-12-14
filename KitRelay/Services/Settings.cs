namespace KitRelay;
internal static class Settings
{
 public static bool Active{get=>Preferences.Default.Get("active-only",false);set=>Preferences.Default.Set("active-only",value);}
 public static int Sort{get=>Math.Clamp(Preferences.Default.Get("sort-v2",0),0,3);set=>Preferences.Default.Set("sort-v2",value);}
 public static int Days{get=>Math.Clamp(Preferences.Default.Get("days-v2",3),1,30);set=>Preferences.Default.Set("days-v2",value);}
 public static int DefaultDays{get=>Math.Clamp(Preferences.Default.Get("default-loan-days-v4",1),1,90);set=>Preferences.Default.Set("default-loan-days-v4",value);}
 public static bool Artwork{get=>Preferences.Default.Get("artwork-v4",true);set=>Preferences.Default.Set("artwork-v4",value);}
 public static int Mode{get=>Math.Clamp(Preferences.Default.Get("theme-v2",0),0,2);set=>Preferences.Default.Set("theme-v2",value);}
 public static AppTheme Theme=>Mode==1?AppTheme.Light:Mode==2?AppTheme.Dark:AppTheme.Unspecified;
 public static void Apply(){if(Application.Current is { } app)app.UserAppTheme=Theme;}
}
