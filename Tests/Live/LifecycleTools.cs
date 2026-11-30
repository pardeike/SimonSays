using System;
using System.Linq;
using RimBridgeServer.Sdk;
using UnityEngine;
using Verse;
using Controller = SimonSays.Simon;

namespace SimonSays.LiveTests
{
    // Test-only global companion. The public package never contains this assembly.
    public sealed class LifecycleTools
    {
        [Tool("simonsays/lifecycle_test", Description="Stage or inspect a Simon Says lifecycle regression on an isolated test game. Actions: state, start, pending, expire, stop, title.")]
        public static object Run(
            [ToolParameter(Description="Action: state, start, pending, expire, stop, or title.", Required=false, DefaultValue="state")] string action="state",
            [ToolParameter(Description="Task id for start or pending.", Required=false, DefaultValue=20)] int task=20)
        {
            if (action=="start") Controller.StartTask(task);
            else if(action=="pending")
            {
                Controller.Instance.StopTask(false);
                Controller.Instance.nextTask=task;
                Find.WindowStack.Add(new Dialog());
            }
            else if(action=="expire") Controller.Instance.endTimeTicks=DateTime.UtcNow.AddSeconds(-1).Ticks;
            else if(action=="stop") Controller.Instance.StopTask(false);
            else if(action=="title") GenScene.GoToMainMenu();
            else if(action!="state") throw new ArgumentException("Unknown lifecycle action");
            return new
            {
                success=true,
                programState=Current.ProgramState.ToString(),
                currentTask=Controller.Instance.currentTask,
                nextTask=Controller.Instance.nextTask,
                endTimeTicks=Controller.Instance.endTimeTicks,
                cursorVisible=Cursor.visible,
                cameraClip=Find.CameraDriver?.MyCamera?.farClipPlane,
                dialogs=Find.WindowStack?.Windows.Count(w=>w is Dialog) ?? 0,
                tunnelMapRetained=Controller.tunnelVisionMap!=null,
                reverseTunnelMapRetained=Controller.reverseTunnelVisionMap!=null
            };
        }
    }
}
