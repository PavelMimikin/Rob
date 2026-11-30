using Game.Global.UI.Map;
using UI;
using UnityEngine;

namespace Game.Battle.Achievement
{
	public class AchievementsDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public CompositeButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public MapView MapView { get; private set; }

		[field: SerializeField]
		public PointerButtonView Background { get; private set; }

		[field: SerializeField]
		public AchievementStickerView[] Stickers { get; private set; }

		[field: SerializeField]
		public AchievementTooltipView Tooltip { get; private set; }

		[field: SerializeField]
		public RectTransform SafeZone { get; private set; }
	}
}
