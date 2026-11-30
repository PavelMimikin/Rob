using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.Ui
{
	public static class TooltipRules
	{
		public const float TooltipEnterTime = 0.3f;

		public static bool TryGetRequiredAuthorityLevel(CumulativeItemDescription cumulativeItem, out int level)
		{
			level = default(int);
			return false;
		}

		public static Vector2 GetPosition(Vector2 targetTopLeftCorner, Vector2 targetSize, Vector2 tooltipSize, TooltipPositionSettings settings)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
