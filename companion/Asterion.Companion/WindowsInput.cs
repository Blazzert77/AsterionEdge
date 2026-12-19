using System.Diagnostics;
using System.Runtime.InteropServices;
using Asterion.Core;
namespace Asterion.Companion;

public static class WindowsInput
{
    [StructLayout(LayoutKind.Sequential)] struct Input { public uint type; public Union data; }
    [StructLayout(LayoutKind.Explicit)] struct Union { [FieldOffset(0)] public Keyboard ki; [FieldOffset(0)] public Mouse mi; }
    [StructLayout(LayoutKind.Sequential)] struct Keyboard { public ushort vk, scan; public uint flags,time; public UIntPtr extra; }
    [StructLayout(LayoutKind.Sequential)] struct Mouse { public int dx,dy; public uint data,flags,time; public UIntPtr extra; }
    [DllImport("user32.dll",SetLastError=true)] static extern uint SendInput(uint count,Input[] inputs,int size);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr window,out uint pid);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr window);
    public static string ForegroundName()
    {
        if(!OperatingSystem.IsWindows())return "";
        GetWindowThreadProcessId(GetForegroundWindow(),out uint pid);
        try { using var p=Process.GetProcessById((int)pid); return p.ProcessName; } catch { return ""; }
    }
    [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr window);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] static extern bool AttachThreadInput(uint from,uint to,bool attach);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    static bool GameInFront()=>ForegroundName().Equals("StarCitizen",StringComparison.OrdinalIgnoreCase);
    /// <summary>Gives the focus back to the running game after a tap on the touch screen. Never starts or restores a minimized game.</summary>
    public static async Task<bool> FocusGame()
    {
        if(!OperatingSystem.IsWindows())return false;
        if(GameInFront())return true;
        IntPtr game=IntPtr.Zero;var processes=Process.GetProcessesByName("StarCitizen");
        try{foreach(var p in processes)if(p.MainWindowHandle!=IntPtr.Zero)game=p.MainWindowHandle;}catch(InvalidOperationException){}
        finally{foreach(var p in processes)p.Dispose();}
        if(game==IntPtr.Zero||IsIconic(game))return false;
        // Windows lets a process change the active window only if it produced the last input: send an empty mouse event first.
        SendInput(1,[new(){type=0}],Marshal.SizeOf<Input>());SetForegroundWindow(game);
        for(int i=0;i<24;i++)
        {
            if(GameInFront()){await Task.Delay(60);return true;}   // let the game notice before the order arrives
            if(i==8)
            {
                uint front=GetWindowThreadProcessId(GetForegroundWindow(),out _),self=GetCurrentThreadId();
                bool attached=front!=0&&front!=self&&AttachThreadInput(self,front,true);
                try{BringWindowToTop(game);SetForegroundWindow(game);}finally{if(attached)AttachThreadInput(self,front,false);}
            }
            await Task.Delay(15);
        }
        return false;
    }
    /// <param name="release">When given, the key stays down until this task ends, five seconds at most.</param>
    public static async Task Send(KeyChord chord,int ms,Task? release=null)
    {
        if(!OperatingSystem.IsWindows()||!GameInFront())throw new InvalidOperationException("Star Citizen n’est pas la fenêtre active : clique une fois dans le jeu");
        List<Input> down=[],up=[];
        foreach(var scan in chord.ScanCodes)
        {
            uint extended=(scan&0x100)!=0?1u:0u;
            down.Add(new(){type=1,data=new(){ki=new(){scan=(ushort)(scan&0xff),flags=8|extended}}});
            up.Insert(0,new(){type=1,data=new(){ki=new(){scan=(ushort)(scan&0xff),flags=8|extended|2}}});
        }
        if(chord.MouseButton>0)
        {
            down.Add(new(){type=0,data=new(){mi=new(){data=(uint)chord.MouseButton,flags=0x80}}});
            up.Add(new(){type=0,data=new(){mi=new(){data=(uint)chord.MouseButton,flags=0x100}}});
        }
        try
        {
            if(SendInput((uint)down.Count,down.ToArray(),Marshal.SizeOf<Input>())!=down.Count) throw new InvalidOperationException("Windows bloque la touche : lance Asterion avec les mêmes droits que le jeu");
            // Interrupt long presses when focus changes; always release all keys in finally.
            long start=Environment.TickCount64,end=start+(release==null?Math.Clamp(ms,30,1500):5000);
            while(Environment.TickCount64<end&&!(release is {IsCompleted:true}&&Environment.TickCount64-start>=ms))
            {
                if(!GameInFront())throw new InvalidOperationException("Commande interrompue : Star Citizen a perdu le focus");
                await Task.Delay(15);
            }
        }
        finally { SendInput((uint)up.Count,up.ToArray(),Marshal.SizeOf<Input>()); }
    }
}
