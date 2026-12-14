using Microsoft.Maui.Controls.Shapes;
namespace KitRelay;
internal static class Ui
{
 private static Color C(string value)=>Color.FromArgb(value);
 public static void Canvas(VisualElement view)=>view.SetAppThemeColor(VisualElement.BackgroundColorProperty,C("#EDF3F4"),C("#101C29"));
 public static Label Text(string text,double size=15,bool bold=false,bool muted=false)
 {
  var l=new Label{Text=text,FontSize=size,FontAttributes=bold?FontAttributes.Bold:FontAttributes.None,LineBreakMode=LineBreakMode.WordWrap};
  l.SetAppThemeColor(Label.TextColorProperty,C(muted?"#41566B":"#10243A"),C(muted?"#B9CBDD":"#F1F7FC"));return l;
 }
 public static Button Button(string label,bool primary=false,bool danger=false)
 {
  var b=new Button{Text=label,MinimumHeightRequest=48,CornerRadius=14,Padding=new Thickness(12,6),FontSize=14,FontAttributes=FontAttributes.Bold};
  b.SetAppThemeColor(VisualElement.BackgroundColorProperty,C(danger?"#FCE4DE":primary?"#075D57":"#DFEBEE"),C(danger?"#57312E":primary?"#18766D":"#263C50"));
  b.SetAppThemeColor(Microsoft.Maui.Controls.Button.TextColorProperty,primary?Colors.White:C(danger?"#842F24":"#173F50"),C(danger?"#FFE3DE":"#F2FBFF"));return b;
 }
 public static Border Card(View child,double pad=14)
 {
  var b=new Border{Content=child,Padding=pad,StrokeThickness=0,StrokeShape=new RoundRectangle{CornerRadius=18}};
  b.SetAppThemeColor(VisualElement.BackgroundColorProperty,Colors.White,C("#192C3E"));return b;
 }
 public static VerticalStackLayout Stack(params View[] views)
 {
  var s=new VerticalStackLayout{Spacing=8};foreach(var v in views)s.Children.Add(v);return s;
 }
 public static Grid Pair(View a,View b,bool bAuto=false)
 {
  var grid=new Grid{ColumnSpacing=8};grid.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Star});
  grid.ColumnDefinitions.Add(new ColumnDefinition{Width=bAuto?GridLength.Auto:GridLength.Star});
  grid.Children.Add(a);grid.Children.Add(b);Grid.SetColumn(b,1);return grid;
 }
 public static Image Icon(string file,double size=46)=>new(){Source=file,WidthRequest=size,HeightRequest=size,Aspect=Aspect.AspectFit,VerticalOptions=LayoutOptions.Center,HorizontalOptions=LayoutOptions.Center,InputTransparent=true};
 public static View Hero(string eyebrow,string title,string description,string image)
 {
  var kicker=new Label{Text=eyebrow,TextColor=C("#82E6D1"),FontSize=12,FontAttributes=FontAttributes.Bold};
  var heading=new Label{Text=title,TextColor=Colors.White,FontSize=28,FontAttributes=FontAttributes.Bold};
  SemanticProperties.SetHeadingLevel(heading,SemanticHeadingLevel.Level1);
  var sub=new Label{Text=description,TextColor=C("#DAEAF5"),FontSize=14};
  View content=Stack(kicker,heading,sub);
  if(Settings.Artwork)content=Pair(content,Icon(image,72),true);
  return new Border{StrokeThickness=0,StrokeShape=new RoundRectangle{CornerRadius=22},BackgroundColor=C("#102A40"),Padding=16,Content=content};
 }
 public static View Stat(string title,string value,double? fraction=null)
 {
  var body=Stack(Text(title,13,false,true),Text(value,20,true));
  if(fraction.HasValue)
  {
   var bar=new ProgressBar{Progress=Math.Clamp(fraction.Value,0,1),ProgressColor=C("#159D86")};
   SemanticProperties.SetDescription(bar,$"{title}: {fraction.Value:P0}");body.Children.Add(bar);
  }
  return Card(body);
 }
 public static string Present(string? value)=>string.IsNullOrWhiteSpace(value)?"Not set":value;
}
