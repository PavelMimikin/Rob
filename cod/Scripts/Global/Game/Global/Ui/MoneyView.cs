using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Ui
{
	public class MoneyView : MonoBehaviour
	{
		public enum MovingState
		{
			Default = 0,
			MoveLeft = 1
		}

		public enum LoadingState
		{
			Loaded = 0,
			Loading = 1
		}

		private const float _duration = 0.5f;

		[SerializeField]
		private Currency _currency;

		[SerializeField]
		private TextMeshProUGUI _moneyText;

		[SerializeField]
		private StateGroup _movingState;

		private long _wasCurrentValue;

		private long _currentValue;

		private long _targetValue;

		private float _lerp;

		private int _oldSize;

		[field: SerializeField]
		public EnumStateElement<LoadingState> LoadingStateElement { get; private set; }

		[field: SerializeField]
		public RectTransform Parent { get; private set; }

		public void SetValue(int value)
		{
		}

		public void SetValueInstant(long value)
		{
		}

		public void SetMovingState(MovingState state)
		{
		}

		private void Update()
		{
		}

		private void OnEnable()
		{
		}

		private void SetCurrentValue()
		{
		}
	}
}
