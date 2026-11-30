using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Achievement
{
	public class AchievementTooltipView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _rewardContainer;

		[field: SerializeField]
		public RectTransform RectTransform { get; private set; }

		[field: SerializeField]
		public TextLabel<LocalizedString> Condition { get; private set; }

		[field: SerializeField]
		public TextLabel<LocalizedString> RewardName { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SkinCenterButton { get; private set; }

		public void SetActive(bool isActive)
		{
		}

		public void SetRewardActive(bool isActive)
		{
		}
	}
}
