using System.Reflection;
using SimonSays;
using UnityEngine;
using Verse;
using Controller = SimonSays.Simon;

int failures=0;
void Check(bool value,string message) { if(!value) throw new Exception(message); }
void Reset()
{
    Controller.Instance=new(); Cursor.visible=true; Current.ProgramState=ProgramState.Playing; Current.Game=new();
    Find.CameraDriver=new(); Find.WindowStack=new(); Find.CurrentMap=new(); LongEventHandler.defer=false; LongEventHandler.queued.Clear();
    Scribe.mode=LoadSaveMode.Inactive;Scribe_Values.values.Clear();
    foreach(var task in Resources.tasks) { task.startAction=null;task.endAction=null;task.eventAction=null;task.tickAction=null;task.duration=120; }
    Resources.tasks[20].startAction=Controller.ReverseTunnelStart;Resources.tasks[20].endAction=Controller.ReverseTunnelEnd;
    Resources.tasks[19].startAction=Controller.FlipMapStart;Resources.tasks[19].endAction=Controller.FlipMapEnd;
}
void Run(string name,Action test) { Reset();try { test();Console.WriteLine("PASS "+name); } catch(Exception e) { failures++;Console.WriteLine("FAIL "+name+": "+e.GetBaseException().Message); } }
void Load(Dictionary<string,object> values)
{
    Scribe_Values.values=values;Scribe.mode=LoadSaveMode.LoadingVars;Controller.Instance.ExposeData();
    Scribe.mode=LoadSaveMode.PostLoadInit;Controller.Instance.ExposeData();Scribe.mode=LoadSaveMode.Inactive;
}
void Transition()
{
    var method=typeof(Controller).GetMethod("ResetForGameChange",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static);
    Check(method!=null,"no lifecycle reset");method.Invoke(null,null);
}
Run("loading an idle save restores a hidden cursor",()=> { Controller.StartTask(20);Check(!Cursor.visible,"task did not hide cursor");Load(new());Check(Cursor.visible,"cursor stayed invisible"); });
Run("saving preserves the active effect and deadline",()=> { Controller.StartTask(20);var end=Controller.Instance.endTimeTicks;Scribe.mode=LoadSaveMode.Saving;Controller.Instance.ExposeData();Check(!Cursor.visible&&Controller.Instance.currentTask==20&&Controller.Instance.endTimeTicks==end,"save changed active task"); });
Run("loading an active task reapplies its effect without extending its deadline",()=> { var end=DateTime.UtcNow.AddMinutes(1).Ticks;Load(new(){["currentTask"]=20,["endTimeTicks"]=end});Check(!Cursor.visible,"loaded effect was not started");Check(Controller.Instance.endTimeTicks==end,"deadline changed"); });
Run("expired saved tasks are inactive immediately after loading",()=> { Load(new(){["currentTask"]=20,["endTimeTicks"]=DateTime.UtcNow.AddSeconds(-1).Ticks});Check(Controller.Instance.currentTask==-1&&Cursor.visible,"expired task retained"); });
Run("invalid saved task ids are discarded",()=> { Load(new(){["currentTask"]=1000,["nextTask"]=1000});Check(Controller.Instance.currentTask==-1&&Controller.Instance.nextTask==-1,"invalid task retained"); });
Run("pending saved prompts are presented again",()=> { Load(new(){["nextTask"]=20});Check(Find.WindowStack.Windows.Count==1,"pending task has no dialog"); });
Run("game transitions restore cursor and release map references",()=> { Controller.StartTask(20);Controller.tunnelVisionMap=new();Controller.reverseTunnelVisionMap=new();Pawn_Position_Patch.midas=new();Pawn_Position_Patch.closenessReady.Add(new());Transition();Check(Cursor.visible&&Controller.Instance.currentTask==-1,"active effect leaked");Check(Controller.tunnelVisionMap==null&&Controller.reverseTunnelVisionMap==null&&Pawn_Position_Patch.midas==null&&Pawn_Position_Patch.closenessReady.Count==0,"old world references retained"); });
Run("queued task starts cannot cross a game transition",()=> { LongEventHandler.defer=true;Controller.StartTask(20);Transition();LongEventHandler.Flush();Check(Cursor.visible&&Controller.Instance.currentTask==-1,"queued start reached next game"); });
Run("a stale dialog cannot start a task in a different controller",()=> { Controller.Instance.nextTask=20;var dialog=new Dialog();Controller.Instance=new();dialog.PostClose();Check(Cursor.visible&&Controller.Instance.currentTask==-1,"stale dialog changed next game"); });
Run("camera cleanup restores the camera that the task changed",()=> { var camera=Find.CameraDriver.MyCamera;camera.farClipPlane=150;Controller.FlipMapStart();Find.CameraDriver=new();var next=Find.CameraDriver.MyCamera;Controller.FlipMapEnd();Check(camera.farClipPlane==150,"original camera not restored");Check(next.farClipPlane==100,"replacement camera changed"); });
Run("GUI task actions do not execute at the title screen",()=> { int calls=0;Resources.tasks[3].eventAction=()=>calls++;Controller.Instance.currentTask=3;Current.ProgramState=ProgramState.Entry;Controller.Instance.OnGUI();Check(calls==0,"game action ran at title screen"); });
Run("loading does not repeat permanent one-shot effects",()=> { int calls=0;Resources.tasks[17].startAction=()=>calls++;Load(new(){["currentTask"]=17,["endTimeTicks"]=DateTime.UtcNow.AddMinutes(1).Ticks});Check(calls==0,"load repeated permanent task effect");Check(Controller.Instance.currentTask==17,"active task lost"); });
Run("real-time tasks expire while the game is paused",()=> { Controller.StartTask(20);Controller.Instance.endTimeTicks=DateTime.UtcNow.AddSeconds(-1).Ticks;Controller.Instance.OnGUI();Check(Cursor.visible&&Controller.Instance.currentTask==-1,"paused task did not expire"); });
Run("returning to title does not repeat the welcome prompt",()=> { Controller.Instance.firstTime=false;Transition();Check(!Controller.Instance.firstTime,"welcome status lost"); });
Run("tunnel effects tolerate an intermediate missing map",()=> { Find.CurrentMap=null;Controller.TunnelVision();Controller.ReverseTunnelVision(); });
Console.WriteLine($"{15-failures}/15 lifecycle tests passed");
return failures==0?0:1;
