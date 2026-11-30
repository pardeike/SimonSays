using RimWorld;
using UnityEngine;
using Verse;

namespace SimonSays
{
	public class Dialog : Window
	{
		readonly Simon owner = Simon.Instance;
		readonly int task = Simon.Instance.nextTask;
		public override Vector2 InitialSize => new(480f, 200f);
		public override string CloseButtonText => "OK".Translate();
		public override bool IsDebug => true;

		public Dialog() : base()
		{
			doCloseButton = true;
			closeOnClickedOutside = false;
			forcePause = true;
			if (task >= 0 && task < Resources.tasks.Length)
				soundAppear = Resources.tasks[task].sound;
		}

		public override void DoWindowContents(Rect inRect)
		{
			if (Simon.Instance != owner || owner.nextTask != task || task < 0 || task >= Resources.tasks.Length)
				return;
			var rect = inRect.LeftPartPixels(64).TopPartPixels(64);
			Widgets.DrawTextureFitted(rect, Textures.simon, 1f);
			rect = inRect.RightPartPixels(inRect.width - 64 - Margin);
			Widgets.Label(rect, $"Simon Says: {Resources.tasks[task].title}");
		}

		public override void PostClose()
		{
			if (Simon.Instance == owner && owner.nextTask == task)
				owner.StartTask();
		}
	}
}
