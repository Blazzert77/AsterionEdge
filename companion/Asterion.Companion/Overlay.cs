using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
namespace Asterion.Companion;

/// <summary>The cockpit in a window of its own, over iCUE on the XENEON EDGE, while the game runs. It never takes the focus from the game. Closed, the iCUE page is back as it was.</summary>
public sealed class Overlay : Form
{
    readonly WebView2 view=new(){Dock=DockStyle.Fill,DefaultBackgroundColor=Color.FromArgb(6,16,25)};
    protected override bool ShowWithoutActivation=>true;
    protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08000000|0x00000080|0x00000008;return p;}} // no activation, not in Alt+Tab, on top
    protected override void WndProc(ref Message m){if(m.Msg==0x0021){m.Result=3;return;}base.WndProc(ref m);} // a touch does not activate the window

    Overlay(Screen screen)
    {
        FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;Bounds=screen.Bounds;BackColor=Color.FromArgb(6,16,25);Text="Asterion Edge · cockpit";Controls.Add(view);
    }
    /// <summary>The XENEON EDGE is 2560×720: very wide and low, or the reverse when it stands upright. Large ultra-wide screens are never taken for it.</summary>
    public static Screen? Find(string chosen)
    {
        if(chosen!="")return Screen.AllScreens.FirstOrDefault(s=>s.DeviceName.Equals(chosen,StringComparison.OrdinalIgnoreCase));
        return Screen.AllScreens.Where(s=>{double a=Math.Max(s.Bounds.Width,s.Bounds.Height),b=Math.Min(s.Bounds.Width,s.Bounds.Height);return b<=800&&a/b is >3.2 and <4;}).OrderBy(s=>s.Primary).FirstOrDefault();
    }
    public static async Task<Overlay> Open(Screen screen,int port)
    {
        var form=new Overlay(screen);
        try
        {
            form.Show();form.Bounds=screen.Bounds;
            var environment=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Config.DataDir,"ecran"));
            await form.view.EnsureCoreWebView2Async(environment);
            var s=form.view.CoreWebView2.Settings;s.AreDefaultContextMenusEnabled=false;s.IsStatusBarEnabled=false;s.IsZoomControlEnabled=false;s.IsPinchZoomEnabled=false;s.IsSwipeNavigationEnabled=false;s.AreDevToolsEnabled=false;s.AreBrowserAcceleratorKeysEnabled=false;
            string home=$"http://127.0.0.1:{port}/";
            form.view.CoreWebView2.NavigationStarting+=(_,e)=>{if(!e.Uri.StartsWith(home,StringComparison.Ordinal))e.Cancel=true;};
            form.view.CoreWebView2.NewWindowRequested+=(_,e)=>e.Handled=true;
            form.view.CoreWebView2.Navigate(home+"?ecran=1");
            return form;
        }
        catch{form.Dispose();throw;}
    }
}

/// <summary>Opens and closes the window with the game. Called every second by the main window.</summary>
public sealed class AutoShow(Engine engine)
{
    Overlay? window;bool opening,dismissed,asked;DateTime stopped=DateTime.MinValue;
    public void Attach(Control ui)=>engine.OverlayAsked+=on=>{try{ui.BeginInvoke(()=>{if(on){dismissed=false;}else{dismissed=true;asked=false;Hide();}});}catch(InvalidOperationException){}};
    public void ShowNow(){dismissed=false;asked=true;}
    void Hide(){if(window==null)return;window.Close();window.Dispose();window=null;engine.OverlayVisible=false;engine.Log.Write("Cockpit window closed");}
    public async void Tick()
    {
        if(engine.Running)stopped=DateTime.MinValue;else{if(stopped==DateTime.MinValue)stopped=DateTime.UtcNow;dismissed=false;}
        bool wanted=asked||engine.Config.AutoShow&&engine.Running&&!dismissed;
        // A short stop of the game (crash, restart) does not make the screen flicker.
        if(window!=null&&!asked&&!engine.Config.AutoShow)Hide();
        else if(window!=null&&!wanted&&(DateTime.UtcNow-stopped).TotalSeconds>4&&!engine.Running)Hide();
        if(window!=null){if(window.IsDisposed){window=null;engine.OverlayVisible=false;}else if(!window.TopMost)window.TopMost=true;return;}
        if(!wanted||opening)return;
        opening=true;
        try
        {
            var screen=Overlay.Find(engine.Config.AutoShowScreen);
            if(screen==null){if(engine.OverlayError=="")engine.Log.Write("Cockpit window: no XENEON EDGE among "+string.Join(", ",Screen.AllScreens.Select(s=>$"{s.DeviceName} {s.Bounds.Width}x{s.Bounds.Height}")));engine.OverlayError="XENEON EDGE introuvable parmi les écrans de Windows";asked=false;return;}
            window=await Overlay.Open(screen,engine.Config.Port);engine.OverlayVisible=true;engine.OverlayError="";engine.Log.Write($"Cockpit window opened on {screen.DeviceName} {screen.Bounds.Width}x{screen.Bounds.Height}");
        }
        catch(Exception e)
        {
            if(engine.OverlayError=="")engine.Log.Write("Cockpit window failed: "+e.GetType().Name+" "+e.Message);
            engine.OverlayError=e is WebView2RuntimeNotFoundException?"Il manque « Microsoft Edge WebView2 » sur ce PC":"Ouverture impossible, voir le journal";asked=false;dismissed=true;
        }
        finally{opening=false;}
    }
    public void Close()=>Hide();
}
