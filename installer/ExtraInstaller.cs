using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
partial class Installer {
 class Asset {
  public string path,old,current,backup,temp,delta,src,dst;
  public int length;
  public Asset(string d,string name,string original,string target,int size,string key,string id){
   path=Path.Combine(d,name);backup=path+".scissors-cn.bak";temp=path+"."+id;
   CleanPath(path);CleanPath(backup);
   old=original;current=target;length=size;delta=key;src=Hash(path);dst=Hash(backup);
  }
  public bool Safe(){return (src==old&&(dst=="-"||dst==old))||(src==current&&dst==old);}
  public void Stage(){
   if(delta=="delta"){Build(path,temp);return;}
   var orig=File.ReadAllBytes(path);
   using(var r=new BinaryReader(Payload(delta)))using(var w=new FileStream(temp,FileMode.CreateNew)){
    while(r.BaseStream.Position<r.BaseStream.Length){
     int at=r.ReadInt32(),n=r.ReadInt32();
     Need(n>0&&at>=-1&&w.Length+n<=length,"差分边界错误");
     if(at==-1){byte[] b=r.ReadBytes(n);Need(b.Length==n,"载荷不完整");w.Write(b,0,n);}
     else w.Write(orig,at,n);
    }
    w.Flush(true);Need(w.Length==length,"目标长度错误");
   }
   Need(Hash(temp)==current,"目标校验失败 "+delta);
  }
 }
 static string Run(string root,string action){
  Need(!String.IsNullOrWhiteSpace(root),"请选择游戏目录。");
  root=Path.GetFullPath(root.Trim().Trim('"'));
  string d=Path.Combine(root,Game+"_Data"),m=Path.Combine(d,"resources.assets.scissors-cn.txt");
  string z=Path.Combine(d,"StreamingAssets","Translations","zh-CN.json"),tmp=Path.Combine(d,"Managed","Unity.TextMeshPro.dll");
  string meta=Path.Combine(d,"sharedassets3.assets");
  foreach(string p in new[]{m,z,tmp,meta})CleanPath(p);
  Need(File.Exists(Path.Combine(root,Game+".exe"))&&Directory.Exists(Path.GetDirectoryName(z)),"请选择含游戏 EXE 的根目录。");
  bool owned=File.Exists(m);
  if(owned&&File.ReadAllText(m)==Record){
   if(action=="restore")return Legacy(root,action);
   if(action=="check")return "已检测到预览版 1。请先恢复原版，再安装正式版 v1.0.0。\r\n"+Legacy(root,"check");
   throw new IOException("检测到预览版 1，请先恢复原版，再安装正式版 v1.0.0。");
  }
  string spec;
  using(var reader=new StreamReader(Payload("spec")))spec=reader.ReadToEnd();
  string record="ScissorsCN preview.2\nresources.assets "+O+" "+C+"\nzh-CN.json "+Z+"\n"+spec;
  // Preview 2 used the same asset hashes. Keep its exact record for recovery.
  if(!owned || File.ReadAllText(m)!=record)record=record.Replace("ScissorsCN preview.2","ScissorsCN 1.0.0");
  Need(!owned||File.ReadAllText(m)==record,"安装记录未知，停止操作。");
  string id=Guid.NewGuid().ToString("N"),lang=z+"."+id;
  var list=new List<Asset>{new Asset(d,"resources.assets",O,C,45951240,"delta",id)};
  foreach(string row in spec.Split('\n')){
   var s=row.Split(' ');list.Add(new Asset(d,s[0],s[1],s[2],int.Parse(s[3]),s[0],id));
  }
  string zh=Hash(z),th=Hash(tmp);
  bool metaOK=Hash(meta)=="DCDEECAE3DD7D5ECD5F8DED306338C2E9E653382BD78C2DEC0609B910AFA3661";
  metaOK=metaOK&&Hash(Path.Combine(d,"sharedassets1.assets"))=="C1707B8CC11D1C4781287152AB9C97F30CF9AFDA2B202EA9E0BAA231919850EC";
  bool clean=!owned&&zh=="-"&&list.All(x=>x.src==x.old&&x.dst=="-");
  bool valid=owned&&(zh==Z||zh=="-")&&list.All(x=>x.Safe());
  bool done=valid&&zh==Z&&list.All(x=>x.src==x.current);
  string state=done?"已安装，文件校验通过":valid?"事务未完成，请恢复原版":clean?"原版，差分源匹配":"明确不兼容，资源或备份存在冲突";
  if(!metaOK||th=="-")state+="，明确不兼容，贴图索引不匹配或缺少 TMP";
  else if(th!=T)state+="，TMP 兼容性未知";
  else if(clean)state+="，资源兼容";
  string info=state+"\r\nTMP "+th+"\r\n贴图索引 "+(metaOK?"通过":"不匹配")+"\r\n中文 "+zh;
  foreach(var x in list)info+="\r\n"+x.delta+" "+(x.src==x.old?"原版":x.src==x.current?"汉化":"未知")+" "+x.src+" 备份 "+x.dst;
  if(action=="check")return info;
  Need(Process.GetProcessesByName(Game).Length==0,"请先退出游戏。");
  if(action=="restore"){
   if(clean)return "已是原版";
   Need(valid,"无法安全恢复，已保留文件。\r\n"+info);
   foreach(var x in list)if(x.src==x.current){
    File.Copy(x.backup,x.temp);
    Need(Hash(x.temp)==x.old&&Hash(x.path)==x.current,"恢复前文件变化");
    File.Replace(x.temp,x.path,null);
   }
   Need(list.All(x=>Hash(x.path)==x.old),"原版校验失败");
   if(zh==Z){Need(Hash(z)==Z,"译文发生变化");File.Delete(z);}
   foreach(var x in list)if(File.Exists(x.backup)){Need(Hash(x.backup)==x.old,"备份已变");File.Delete(x.backup);}
   Need(File.ReadAllText(m)==record,"记录已变");File.Delete(m);
   return "已恢复原版，未更改用户设置。";
  }
  Need(action=="install"||action=="force","未知操作");
  if(done)return state;
  Need(clean&&metaOK&&th!="-",info);
  Need(th==T||action=="force","兼容性未知，请先确认风险。");
  Need(new DriveInfo(Path.GetPathRoot(d)).AvailableFreeSpace>110000000,"请预留 110 MB 空间");
  try{
   foreach(var x in list)x.Stage();
   using(var stream=Payload("zh"))using(var f=new FileStream(lang,FileMode.CreateNew)){stream.CopyTo(f);f.Flush(true);}
   Need(Hash(lang)==Z&&!File.Exists(z),"译文校验失败");
   using(var w=new StreamWriter(new FileStream(m,FileMode.CreateNew)))w.Write(record);
   try{
    foreach(var x in list){File.Copy(x.path,x.backup);Need(Hash(x.backup)==x.old,"备份失败");}
    foreach(var x in list){
     Need(Hash(x.path)==x.old&&Hash(x.temp)==x.current,"文件发生变化");
     File.Replace(x.temp,x.path,null);
    }
    File.Move(lang,z);
    Need(list.All(x=>Hash(x.path)==x.current)&&Hash(z)==Z,"安装校验失败");
   }catch{Run(root,"restore");throw;}
  }finally{
   foreach(var x in list)if(File.Exists(x.temp))File.Delete(x.temp);
   if(File.Exists(lang))File.Delete(lang);
  }
  return "安装成功。请在 Settings → Language 选择简体中文。";
 }
}
