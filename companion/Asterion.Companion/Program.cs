namespace Asterion.Companion;
static class Program
{
    [STAThread] static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        bool portable=args.Contains("--portable");
        bool background=args.Contains("--background");
        bool simulate=args.Contains("--simulate");
        if(portable) Config.DataDir=Path.Combine(AppContext.BaseDirectory,"data");
        int index=Array.IndexOf(args,"--data");if(index>=0&&index+1<args.Length)Config.DataDir=Path.GetFullPath(args[index+1]);
        string mutexName=@"Local\AsterionEdgeCompanion";
        if(simulate&&index>=0)mutexName+="-test-"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Config.DataDir.ToUpperInvariant())))[..16];
        using var mutex=new Mutex(true,mutexName,out bool first);
        if(!first){if(args.Contains("--tablet"))System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("http://127.0.0.1:32147/tablet"){UseShellExecute=true});else if(!background)MessageBox.Show("Asterion Edge est déjà ouvert.");return;}
        try
        {
            var config=Config.Load();
            if(!portable)
            {
                // The installer enables autostart. Keep the UI in sync with the real Windows state.
                config.StartWithWindows=StartupManager.IsEnabled();
                config.Save();
            }
            using var engine=new Engine(config);
            // Whatever goes wrong leaves a trace in the journal.
            AppDomain.CurrentDomain.UnhandledException+=(_,e)=>engine.Log.Write("ERROR "+e.ExceptionObject.ToString()!.ReplaceLineEndings(" | "));
            TaskScheduler.UnobservedTaskException+=(_,e)=>{engine.Log.Write("ERROR "+e.Exception.GetBaseException().ToString().ReplaceLineEndings(" | "));e.SetObserved();};
            Application.ThreadException+=(_,e)=>engine.Log.Write("ERROR "+e.Exception.ToString().ReplaceLineEndings(" | "));
            Application.Run(new MainForm(engine,simulate,background,portable));
        }
        catch(Exception e){MessageBox.Show(e.Message,"Asterion Edge — démarrage impossible");}
    }
}
