using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
partial class Installer {
 const string Game="The Night of the Scissors";
 static string Caption(){
#if V2
  return "剪刀之夜  |  简体中文正式版 v1.0.0";
#else
  return Game+"  |  简体中文预览版 1";
#endif
 }
 const string O="741C95CE4EEB85BE36AFAA8E896100B2105A7E02FEA58DDB6EBDEE8F7C1B291B";
 const string C="3EE2338E3F7B44182054D5AE97CC137E1882119CB843791ACD1F2D61B6AA7C6A";
 const string Z="D9AD462031298579B5CADE11B55499A4F567DF9EF48F898818D967A34F32DF90";
 const string T="EA19B6AF7D267A464CE6D081D19E9248D91F02F012C9F313157712EFEB2FF08C";
 const string Record="Scissors CN preview.1\nresources.assets "+O+" -> "+C+"\nStreamingAssets/Translations/zh-CN.json "+Z;
 static void Need(bool ok,string msg){if(!ok)throw new IOException(msg);}
 static string Hash(string p){
  if(!File.Exists(p))return "-";
  using(var f=File.OpenRead(p))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(f)).Replace("-","");
 }
 static Stream Payload(string key){return Assembly.GetExecutingAssembly().GetManifestResourceStream(key);}
 static void CleanPath(string p){
  for(string q=p;q!=null;q=Path.GetDirectoryName(q)){
   if(File.Exists(q)||Directory.Exists(q))Need((File.GetAttributes(q)&FileAttributes.ReparsePoint)==0,"路径含链接，请使用真实目录。");
  }
 }
 static void Build(string src,string dst){
  byte[] orig=File.ReadAllBytes(src);
  using(var input=new BinaryReader(Payload("delta")))
  using(var output=new FileStream(dst,FileMode.CreateNew)){
   while(input.BaseStream.Position<input.BaseStream.Length){
    int off=input.ReadInt32(),n=input.ReadInt32();
    Need(n>0 && output.Length+n<=45951240 && off>=-1,"载荷损坏");
    if(off==-1){byte[] raw=input.ReadBytes(n);Need(raw.Length==n,"载荷不完整");output.Write(raw,0,n);}
    else output.Write(orig,off,n);
   }
   Need(output.Length==45951240,"目标长度错误");
   output.Flush(true);
  }
  Need(Hash(dst)==C,"目标校验失败，未提交。");
 }
#if V2
 static string Legacy(string root,string action){
#else
 static string Run(string root,string action){
#endif
  Need(!String.IsNullOrWhiteSpace(root),"请选择游戏目录。");
  root=Path.GetFullPath(root.Trim().Trim('"'));
  string d=Path.Combine(root,Game+"_Data"),a=Path.Combine(d,"resources.assets"),b=a+".scissors-cn.bak",m=a+".scissors-cn.txt";
  string z=Path.Combine(d,"StreamingAssets","Translations","zh-CN.json");
  string tmp=Path.Combine(d,"Managed","Unity.TextMeshPro.dll");
  foreach(string path in new[]{a,b,m,z,tmp})CleanPath(path);
  Need(File.Exists(Path.Combine(root,Game+".exe")) && Directory.Exists(Path.GetDirectoryName(z)),"明确不兼容。请选择含游戏 EXE 的根目录。");
  string ah=Hash(a),bh=Hash(b),zh=Hash(z),th=Hash(tmp);
  bool owned=File.Exists(m);
  if(owned)Need(File.ReadAllText(m)==Record,"未知安装记录，已停止。");
  string info="\r\nresources.assets  "+ah+"\r\nTMP  "+th+"\r\n中文  "+zh+"\r\n备份  "+bh;
  bool valid=owned && bh==O && (ah==O||ah==C) && (zh==Z||zh=="-");
  bool done=valid&&ah==C&&zh==Z;
  bool clean=!owned&&bh=="-"&&zh=="-"&&ah==O;
  string state=done?"已安装，文件校验通过":valid?"安装或恢复中断，请恢复原版":clean?"原版，差分源匹配":"明确不兼容，源文件不匹配或存在未知修改";
  if(th=="-")state+="，缺少 TMP";
  else if(th!=T)state+="，运行兼容性未知";
  else if(clean)state+="，已验证资源兼容";
  if(action=="check")return state+info;
  Need(Process.GetProcessesByName(Game).Length==0,"请先退出游戏。");
  if(action=="restore"){
   if(clean)return "已是原版";
   Need(valid,"无法安全恢复，已保留所有文件。"+info);
   if(ah==C){
    string t=a+"."+Guid.NewGuid().ToString("N");
    File.Copy(b,t);
    Need(Hash(t)==O && Hash(a)==C,"备份或当前文件变化");
    File.Replace(t,a,null);
   }
   Need(Hash(a)==O,"恢复校验失败");
   if(zh==Z){Need(Hash(z)==Z,"译文已被修改");File.Delete(z);}
   Need(!File.Exists(z)&&Hash(b)==O&&File.ReadAllText(m)==Record,"文件发生变化，备份保留");
   File.Delete(b);File.Delete(m);
   return "已恢复原版，未更改用户设置。";
  }
  Need(action=="install"||action=="force","未知操作");
  if(done)return state;
  Need(clean&&th!="-",state+info);
  Need(th==T||action=="force","兼容性未知，需明确选择尝试强制安装。"+info);
  Need(new DriveInfo(Path.GetPathRoot(d)).AvailableFreeSpace>55000000,"空间不足，请预留至少 55 MB。");
  string id=Guid.NewGuid().ToString("N"),stage=a+"."+id,lang=z+"."+id;
  try{
   Build(a,stage);
   using(var stream=Payload("zh"))using(var file=new FileStream(lang,FileMode.CreateNew)){stream.CopyTo(file);file.Flush(true);}
   Need(Hash(lang)==Z&&Hash(a)==O&&!File.Exists(z),"输入或译文校验失败");
   File.Copy(a,b);
   Need(Hash(b)==O,"备份校验失败");
   using(var file=new StreamWriter(new FileStream(m,FileMode.CreateNew)))file.Write(Record);
   try{
    Need(Hash(a)==O&&Hash(stage)==C&&Hash(lang)==Z,"文件在安装过程中改变");
    File.Replace(stage,a,null);
    File.Move(lang,z);
    Need(Hash(a)==C&&Hash(z)==Z,"安装后校验失败");
   }catch{Run(root,"restore");throw;}
  }finally{if(File.Exists(stage))File.Delete(stage);if(File.Exists(lang))File.Delete(lang);}
  return "安装成功。请在 Settings → Language 选择简体中文。";
 }
 [STAThread]static int Main(string[] args){
  bool first;
  using(var mutex=new Mutex(true,"ScissorsCN_1975180_Install",out first)){
   if(!first){MessageBox.Show("已有安装器正在运行");return 2;}
   if(args.Length==2){try{string s=Run(args[1],args[0]);Console.WriteLine(s);return 0;}catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}}
   Application.EnableVisualStyles();
   var f=new Form{Text=Caption(),ClientSize=new Size(640,346),Font=new Font("Microsoft YaHei UI",10),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false};
   var path=new TextBox{Left=20,Top=48,Width=492};
   var browse=new Button{Text="浏览…",Left=520,Top=46,Width=100,Height=31};
   browse.Click+=delegate{using(var dlg=new FolderBrowserDialog{ShowNewFolderButton=false,Description="选择含游戏 EXE 的文件夹",SelectedPath=path.Text})if(dlg.ShowDialog(f)==DialogResult.OK)path.Text=dlg.SelectedPath;};
   var log=new TextBox{Left=20,Top=141,Width=600,Height=184,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Text="请先退出游戏。恢复前请在游戏中切回 English。"};
   f.Controls.AddRange(new Control[]{path,browse,log,new Label{Left=20,Top=17,Text="游戏目录（可粘贴路径）",AutoSize=true}});
   int i=0;
   foreach(string op in new[]{"check","install","restore","force"}){
    string act=op;
    var btn=new Button{Left=20+152*i,Top=90,Width=144,Height=36,Text=new[]{"检查状态","安装汉化","恢复原版","尝试强制安装"}[i++]};
    btn.Click+=delegate{try{
     if(act=="force"&&MessageBox.Show("仅适用于 TMP 版本未知。可能漏译、显示异常、无法启动或影响存档及平台行为。仅恢复本补丁文件。确认试构建？","风险确认",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
     log.Text=Run(path.Text,act);
    }catch(Exception ex){log.Text=ex.Message;}};
    f.Controls.Add(btn);
   }
   Application.Run(f);return 0;
  }
 }
}
