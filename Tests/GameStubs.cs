// These engine fakes let the production controller run without starting RimWorld.
using System.Reflection;

namespace HarmonyLib
{
    public static class AccessTools { public static FieldInfo Field(Type type, string name) => type.GetField(name); }
    public static class Extensions { public static void Do<T>(this IEnumerable<T> items, Action<T> action) { foreach (var item in items) action(item); } }
}
namespace UnityEngine
{
    public struct Vector2(float x, float y)
    {
        public float x = x, y = y;
        public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x+b.x,a.y+b.y);
        public static Vector2 operator *(Vector2 a,float b) => new(a.x*b,a.y*b);
    }
    public struct Vector3(float x, float y, float z)
    {
        public float x=x,y=y,z=z;
        public static Vector3 zero => new();
        public static Vector3 operator +(Vector3 a,Vector3 b) => new(a.x+b.x,a.y+b.y,a.z+b.z);
    }
    public struct Quaternion { public Vector3 angles; public static Quaternion Euler(Vector3 v) => new() { angles=v }; }
    public class Transform { public Vector3 eulerAngles; public Quaternion rotation { set => eulerAngles=value.angles; } }
    public class Camera { public Transform transform=new(); public float farClipPlane=100; }
    public struct Color { public static Color black => new(); }
    public struct Rect { public float width; public Rect LeftPartPixels(float v)=>this; public Rect TopPartPixels(float v)=>this; public Rect RightPartPixels(float v)=>this; }
    public enum EventType { MouseDown, Repaint }
    public class Event { public static Event current=new(); public EventType type; public int button; public void Use() {} }
    public static class Cursor { public static bool visible=true; }
    public static class Mathf { public static float Sin(float v)=>(float)Math.Sin(v); public static float Cos(float v)=>(float)Math.Cos(v); }
    public static class Time { public static float realtimeSinceStartup; }
}
namespace Verse
{
    using UnityEngine;
    public enum LoadSaveMode { Inactive, Saving, LoadingVars, ResolvingCrossRefs, PostLoadInit }
    public static class Scribe { public static LoadSaveMode mode; }
    public static class Scribe_Values
    {
        public static Dictionary<string,object> values=new();
        public static void Look<T>(ref T value,string key,T defaultValue=default)
        {
            if (Scribe.mode==LoadSaveMode.Saving) values[key]=value;
            if (Scribe.mode==LoadSaveMode.LoadingVars) value=values.TryGetValue(key,out var saved)?(T)saved:defaultValue;
        }
    }
    public interface IExposable { void ExposeData(); }
    public enum ProgramState { Entry, Playing }
    public static class Current { public static ProgramState ProgramState=ProgramState.Playing; public static Game Game=new(); }
    public class Game {}
    public class Window
    {
        public bool doCloseButton,closeOnClickedOutside,forcePause; public object soundAppear; public float Margin=10;
        public virtual Vector2 InitialSize=>new(); public virtual string CloseButtonText=>""; public virtual bool IsDebug=>false;
        public virtual void DoWindowContents(Rect rect) {} public virtual void PostClose() {}
    }
    public class WindowStack { public List<Window> Windows=new(); public void Add(Window w)=>Windows.Add(w); }
    public static class Widgets { public static void DrawTextureFitted(Rect r,object t,float f) {} public static void Label(Rect r,string s) {} }
    public static class Strings { public static string Translate(this string v)=>v; }
    public static class LongEventHandler
    {
        public static bool defer; public static Queue<Action> queued=new();
        public static void ExecuteWhenFinished(Action action) { if(defer) queued.Enqueue(action); else action(); }
        public static bool AnyEventNowOrWaiting=>defer;
        public static void Flush() { defer=false;while(queued.TryDequeue(out var a)) a(); }
    }
    public struct IntVec2(int x,int y)
    {
        public int x=x,y=y; public static IntVec2 Invalid=>new(-999,-999); public bool IsValid=>x!=-999;
        public Vector2 ToVector2()=>new(x,y); public static IntVec2 operator -(IntVec2 a,IntVec2 b)=>new(a.x-b.x,a.y-b.y);
    }
    public struct IntVec3 : IEquatable<IntVec3>
    {
        public int x,z; public static IntVec3 Invalid=>new() { x=-999,z=-999 };
        public float DistanceTo(IntVec3 v)=>0;
        public bool Equals(IntVec3 v)=>x==v.x&&z==v.z; public override bool Equals(object v)=>v is IntVec3 p&&Equals(p);
        public override int GetHashCode()=>HashCode.Combine(x,z);
        public static bool operator ==(IntVec3 a,IntVec3 b)=>a.Equals(b); public static bool operator !=(IntVec3 a,IntVec3 b)=>!a.Equals(b);
    }
    public interface ICellBoolGiver { Color Color {get;} bool GetCellBool(int index); Color GetCellExtraColor(int index); }
    public class CellBoolDrawer
    {
        public CellBoolDrawer(ICellBoolGiver giver,int x,int z,int layer,float alpha) {}
        public void CellBoolDrawerUpdate() {} public void MarkForDraw() {} public void SetDirty() {}
    }
    public static class UI { public static IntVec3 MouseCell()=>new(); }
    public class CellIndices { public IntVec3 IndexToCell(int i)=>new(); }
    public class Map { public IntVec3 Size; public CellIndices cellIndices=new(); public MapPawns mapPawns=new(); public Buildings listerBuildings=new(); }
    public class MapPawns { public List<Pawn> FreeColonists=new(); }
    public class Buildings { public List<Building> allBuildingsColonist=new(); }
    public class Building { public int hitPointsInt; }
    public class Pawn { public bool IsColonistPlayerControlled=true; public PlayerSettings playerSettings=new(); public void Kill(object o) {} }
    public class PlayerSettings { public int displayOrder; }
    public class Selector { public List<object> selected=new(); public Goto gotoController=new(); public void ClearSelection()=>selected.Clear(); }
    public class Goto { public void Deactivate() {} }
    public static class SelectionDrawer { public static void Clear() {} }
    public enum TimeSpeed { Paused, Superfast }
    public class TickManager { public TimeSpeed curTimeSpeed; }
    public class CameraDriver { public Vector3 rootPos; public Camera MyCamera=new(); public Config config=new(); }
    public class Config { public Range sizeRange=new(); }
    public class Range { public float min=11,max=60; }
    public class ColonistBar { public void MarkColonistsDirty() {} }
    public static class Find
    {
        public static WindowStack WindowStack=new(); public static TickManager TickManager=new(); public static Selector Selector=new();
        public static CameraDriver CameraDriver=new(); public static Map CurrentMap=new(); public static List<Map> Maps=new(); public static ColonistBar ColonistBar=new();
    }
    public static class CollectionExtensions { public static T RandomElement<T>(this IEnumerable<T> v)=>v.First(); public static void Shuffle<T>(this T[] v) {} public static bool TryRandomElement<T>(this IEnumerable<T> v,out T result) { result=v.FirstOrDefault();return result!=null; } }
}
namespace RimWorld { public static class MainTabWindowUtility { public static void NotifyAllPawnTables_PawnsChanged() {} } }
namespace Verse.Sound { public static class Sound { public static void PlayOneShotOnCamera(this object value) {} } }
namespace SimonSays
{
    public static class Defs { public static object Thankyou=new(); }
    public static class Textures { public static object simon=new(); }
    public static class Resources
    {
        public class Task { public string title="task"; public object sound=new(); public int duration=120; public Action startAction,tickAction,eventAction,endAction; }
        public static Task[] tasks=Enumerable.Range(0,21).Select(_=>new Task()).ToArray();
    }
    public static class CameraDriver_Update_Patch { public static UnityEngine.Vector3 forcedRootPos; public static float forcedDesiredSize; public static void Remember(float v) { forcedRootPos=Verse.Find.CameraDriver.rootPos;forcedDesiredSize=v; } }
    public static class FloatMenuMakerMap_GetOptions_Patch { public static int offset; }
    public static class Pawn_Position_Patch { public static HashSet<Verse.Pawn> closenessReady=new(); public static Verse.Pawn midas; }
}
