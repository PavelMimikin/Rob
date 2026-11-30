using Game.Global.Ui;
using UnityEngine;

namespace Game.Global.TooltipMini
{
	public class TooltipMiniModel
	{
		public Vector2 Position { get; private set; }

		public Vector2 ItemSize { get; private set; }

		public TooltipMiniContext Context { get; private set; }

		public TooltipPositionSettings PositionSettings { get; private set; }

		public bool IsOpen { get; private set; }

		public void Open(Vector2 targetTopLeftCorner, Vector2 targetSize, TooltipMiniContext context, TooltipPositionSettings positionSettings)
		{
		}

		public void Clear()
		{
		}
	}
}
