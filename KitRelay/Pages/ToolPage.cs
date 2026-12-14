namespace KitRelay;
public abstract class ToolPage : ContentPage
{
    protected readonly VerticalStackLayout Body=new(){Padding=20,Spacing=10};
    private bool busy;
    protected ToolPage(string title)
    {
        Title = title;
        SafeAreaEdges = global::Microsoft.Maui.SafeAreaEdges.All;
        KitDesign.Theme(this);
        Content=new ScrollView{Content=Body};
    }
    protected void Text(string text,bool heading=false)=>Body.Children.Add(KitDesign.Label(text,heading?23:15,heading));
    protected void Action(string text,Func<Task> work)
    {
        var button=KitDesign.Button(text);button.Clicked+=async(_,_)=>await Guard(work);Body.Children.Add(button);
    }
    protected async Task Guard(Func<Task> work)
    {
        if(busy)return;busy=true;
        try{await work();}catch(Exception e){await DisplayAlertAsync("KitRelay",e.Message,"OK");}finally{busy=false;}
    }
}
