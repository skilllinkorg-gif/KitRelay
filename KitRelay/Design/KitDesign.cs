using Microsoft.Maui.Controls.Shapes;
namespace KitRelay;
internal static class KitDesign
{
    public static void Theme(VisualElement view)
        =>view.SetAppThemeColor(VisualElement.BackgroundColorProperty,Color.FromArgb("#F1F5FA"),Color.FromArgb("#101827"));
    public static Label Label(string text,double size=15,bool bold=false,bool muted=false)
    {
        var l=new Label {Text=text,FontSize=size,FontAttributes=bold?FontAttributes.Bold:FontAttributes.None};
        l.SetAppThemeColor(Microsoft.Maui.Controls.Label.TextColorProperty,Color.FromArgb(muted?"#465A74":"#142945"),Color.FromArgb(muted?"#ADC0DA":"#F2F6FF"));
        return l;
    }
    public static Border Card(View content)
    {
        var border=new Border {Content=content,Padding=14,StrokeThickness=0,StrokeShape=new RoundRectangle{CornerRadius=18}};
        border.SetAppThemeColor(VisualElement.BackgroundColorProperty,Colors.White,Color.FromArgb("#1A2940"));
        return border;
    }
    public static Button Button(string title,bool primary=false)
    {
        var b=new Button{Text=title,CornerRadius=13,MinimumHeightRequest=44,FontAttributes=FontAttributes.Bold,FontSize=13};
        b.SetAppThemeColor(VisualElement.BackgroundColorProperty,Color.FromArgb(primary?"#184D91":"#E2ECFB"),Color.FromArgb(primary?"#3166AD":"#234064"));
        b.SetAppThemeColor(Microsoft.Maui.Controls.Button.TextColorProperty,primary?Colors.White:Color.FromArgb("#173B6B"),Colors.White);
        return b;
    }
}
