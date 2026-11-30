using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class TooltipModel
	{
		public enum ScreenIntention
		{
			None = 0,
			Open = 1,
			Close = 2
		}

		public Vector2 Position { get; private set; }

		public Vector2 ItemSize { get; private set; }

		public bool IsOpen { get; set; }

		public bool IsActionsOpen { get; private set; }

		public bool IsDescriptionOpen { get; private set; }

		public ScreenIntention Intention { get; set; }

		public ITooltipContext Context { get; private set; }

		public void Open(ITooltipContext context, Vector2 position, Vector2 itemSize, bool isDescriptionOpen, bool isActionsOpen)
		{
		}

		public void Clear()
		{
		}
	}
}
