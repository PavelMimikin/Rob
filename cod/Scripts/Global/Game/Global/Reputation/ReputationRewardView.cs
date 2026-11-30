using Content.ContentWrappers;
using Game.Global.Rare;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.Reputation
{
	public class ReputationRewardView : MonoBehaviour, IComponentContent
	{
		public enum ProgressLengthState
		{
			Full = 0,
			Half = 1
		}

		private ILoadedContent<Sprite> _spriteContent;

		private bool? _selected;

		[field: SerializeField]
		private ImageView Image { get; set; }

		[field: SerializeField]
		private EnumStateElement<RewardType> RewardState { get; set; }

		[field: SerializeField]
		public EnumStateElement<IconType> IconState { get; private set; }

		[field: SerializeField]
		public RareView Rare { get; private set; }

		[field: SerializeField]
		private EnumStateElement<ProgressLengthState> ProgressLength { get; set; }

		[field: SerializeField]
		public Image Progress { get; private set; }

		[field: SerializeField]
		public TextLabel<int> TattooGradeLabel { get; private set; }

		[field: SerializeField]
		public ClickButtonView Button { get; private set; }

		[field: SerializeField]
		private Animator ButtonAnimation { get; set; }

		[field: SerializeField]
		public GameObject NewNotification { get; private set; }

		[field: SerializeField]
		public GameObject LoadingIndicator { get; private set; }

		public void SetSelected(bool value)
		{
		}

		private void OnEnable()
		{
		}

		public void SetRewardState(RewardType rewardType)
		{
		}

		public void SetProgressLength(ProgressLengthState progressLength)
		{
		}

		public void SetIcon(ILoadedContent<Sprite> spriteContent)
		{
		}

		public void SetProgress(float progress)
		{
		}

		private void Update()
		{
		}

		private void UpdateIcon()
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}

		public void SetNotify(bool isNewReputationItem)
		{
		}
	}
}
