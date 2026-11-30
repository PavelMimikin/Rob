using ColorTheme;
using UnityEngine;

namespace UI
{
	public class SegmentedHealthBarView : BaseHealthBarView
	{
		[SerializeField]
		protected PaletteColor _increasePaletteColor;

		[SerializeField]
		protected PaletteColor _decreasePaletteColor;

		[SerializeField]
		private TwoBarsView[] _bars;

		[SerializeField]
		private bool _alwaysInCenter;

		private int _count;

		private float _segmentLength;

		public void SetAmount(int segmentsCount, float amount)
		{
		}

		public void SetAmountInstantly(int segmentsCount, float amount)
		{
		}

		private void SetSegments(int segmentsCount)
		{
		}

		protected override void ApplyColor(bool isIncrease)
		{
		}

		protected override void SetValue(float current, float target)
		{
		}
	}
}
