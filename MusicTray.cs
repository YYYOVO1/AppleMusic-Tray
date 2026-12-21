using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Automation;
using System.Runtime.InteropServices;
using System.IO;
class MusicTray : Form {
 const string U="user32.dll";
 [DllImport(U)] static extern bool SetProcessDpiAwarenessContext(IntPtr v);
 [DllImport(U)] static extern bool IsWindowVisible(IntPtr h);
 [DllImport(U)] static extern bool IsIconic(IntPtr h);
 [DllImport(U)] static extern bool IsWindow(IntPtr h);
 [DllImport(U)] static extern bool IsWindowEnabled(IntPtr h);
 [DllImport(U)] static extern bool ShowWindowAsync(IntPtr h,int n);
 [DllImport(U)] static extern bool SetForegroundWindow(IntPtr h);
 [DllImport(U)] static extern bool PostMessage(IntPtr h,int m,IntPtr a,IntPtr b);
 [DllImport(U)] static extern bool GetWindowRect(IntPtr h,out RECT r);
 [DllImport(U)] static extern uint GetWindowThreadProcessId(IntPtr h,out int id);
 [DllImport(U)] static extern IntPtr SetWindowLongPtr(IntPtr h,int index,IntPtr v);
 struct RECT {public int L,T,R,B;}
 IntPtr app;
 int pid;
 RECT last;
 bool hidden;
 NotifyIcon tray=new NotifyIcon();
 Timer timer=new Timer();
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ExStyle|=0x08000080;return p;}}
 bool Alive(){int n;return app!=IntPtr.Zero && IsWindow(app) && GetWindowThreadProcessId(app,out n)!=0 && n==pid;}
 void RestoreMusic(){
 if(!Alive())return;
 if(!IsWindowVisible(app)||IsIconic(app))ShowWindowAsync(app,IsIconic(app)?9:5);
 SetForegroundWindow(app);hidden=false;
 }
 void ToTray(){
 RECT r;
 if(!Alive()||!IsWindowEnabled(app)||!GetWindowRect(app,out r)||!r.Equals(last))return;
 Hide();hidden=true;ShowWindowAsync(app,0);
 }
 protected override void OnMouseUp(MouseEventArgs e){if(e.Button==MouseButtons.Left && ClientRectangle.Contains(e.Location))ToTray();}
 void Check(){
 if(!Alive()){
 Hide();tray.Visible=false;hidden=false;timer.Interval=1200;
 foreach(var p in Process.GetProcessesByName("AppleMusic"))using(p){
 var h=p.MainWindowHandle;if(h==IntPtr.Zero)continue;
 var el=AutomationElement.FromHandle(h);
 if(el.Current.ClassName!="WinUIDesktopWin32WindowClass")continue;
 app=h;pid=p.Id;Text="MusicTray.AppleMusic";
 SetWindowLongPtr(Handle,-8,app);
 try{tray.Icon=Icon.ExtractAssociatedIcon(p.MainModule.FileName);}catch{}
 tray.Visible=true;break;
 }
 if(!Alive())return;
 }
 if(!IsWindowVisible(app)||IsIconic(app)||!IsWindowEnabled(app)){Hide();timer.Interval=350;return;}
 hidden=false;timer.Interval=100;
 RECT r;if(!GetWindowRect(app,out r))return;
 if(Visible&&last.Equals(r))return;
 Hide();
 var btn=AutomationElement.FromHandle(app).FindFirst(TreeScope.Descendants,new PropertyCondition(AutomationElement.AutomationIdProperty,"Close"));
 if(btn==null){timer.Interval=600;return;}
 var b=btn.Current.BoundingRectangle;
 if(b.IsEmpty||b.Width<20||b.Height<15||Math.Abs(b.Right-r.R)>32||Math.Abs(b.Top-r.T)>32)return;
 last=r;
 Bounds=new Rectangle((int)b.Left,(int)b.Top,(int)b.Width,(int)b.Height);
 Show();
 }
 MusicTray(){
 AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Opacity=0.01;
 tray.Icon=SystemIcons.Application;tray.Text="Apple Music · 单击打开，右键管理";
 tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)RestoreMusic();};
 var menu=new ContextMenuStrip();
 menu.Items.Add("显示 Apple Music",null,(s,e)=>RestoreMusic());
 menu.Items.Add("隐藏到托盘",null,(s,e)=>ToTray());
 menu.Items.Add("退出 Apple Music",null,(s,e)=>{if(Alive()){RestoreMusic();PostMessage(app,16,IntPtr.Zero,IntPtr.Zero);}});
 menu.Items.Add(new ToolStripSeparator());
 menu.Items.Add("停用托盘助手并取消自启",null,(s,e)=>{
 try{File.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"Apple Music Tray Helper.lnk"));}catch(Exception err){MessageBox.Show(err.Message);}
 Application.ExitThread();});
 tray.ContextMenuStrip=menu;
 Application.ThreadExit+=(s,e)=>{if(hidden)RestoreMusic();tray.Dispose();};
 timer.Tick+=(s,e)=>{try{Check();}catch{Hide();timer.Interval=1000;}};
 timer.Start();
 }
 [STAThread] static void Main(){
 bool first;using(var mutex=new System.Threading.Mutex(true,"Local\\AppleMusicTrayHelperYJC",out first)){
 if(!first)return;
 SetProcessDpiAwarenessContext(new IntPtr(-4));Application.EnableVisualStyles();
 using(var f=new MusicTray()){Application.Run();}
 }}
}
