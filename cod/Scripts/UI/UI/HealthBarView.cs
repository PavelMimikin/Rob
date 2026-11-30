using ColorTheme;
using UnityEngine;

namespace UI
{
	public class HealthBarView : BaseHealthBarView
	{
		public enum HealthState
		{
			Negative = 0,
			Normal = 1
		}

		[SerializeField]
		private PaletteColor _normalPaletteColor;

		[SerializeField]
		private PaletteColor _increasePaletteColor;

		[SerializeField]
		private PaletteColor _decreasePaletteColor;

		[SerializeField]
		private PaletteColor _negativePaletteColor;

		[SerializeField]
		private TwoBarsView _bars;

		[SerializeField]
		private BarView _regenBar;

		[SerializeField]
		private Animation _lowHpAnim;

		[SerializeField]
		private RectTransform _borderHolder;

		[SerializeField]
		private GameObject _border;

		private AnimationState _animState;

		private float _initSpeed;

		private bool _wasInit;

		private float _regenValue;

		private HealthState _healthState;

		protected override void ApplyColor(bool isIncrease)
		{
		}

		protected override void SetValue(float current, float target)
		{
		}

		private void Awake()
		{
		}

		public void SetRegenAmount(float regenValue)
		{
		}

		private void InitOnce()
		{
		}

		public void SetHpState(HealthState healthState)
		{
		}

		public void SetLowHpAnim(bool value)
		{
		}
	}
}
