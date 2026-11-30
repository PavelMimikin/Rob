using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class ForceLeavePanelView : MonoBehaviour
	{
		public enum State
		{
			Heal = 0,
			Handcuff = 1
		}

		[SerializeField]
		private TextMeshProUGUI _timer;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private StateGroup _state;

		private bool _isPlaying;

		[field: SerializeField]
		public ClickButtonView ClickButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView OfferBribeButtonView { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> BribeAmountText { get; private set; }

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		public void PlayOpenAnimation()
		{
		}

		public void SetTimer(long time)
		{
		}

		public void SetState(State state)
		{
		}
	}
}
