using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class PitchGridLayoutGroup : GridLayoutGroup
	{
		[SerializeField]
		public float m_SkewX;

		[SerializeField]
		public float m_SkewY;

		public override void SetLayoutHorizontal()
		{
		}

		public override void SetLayoutVertical()
		{
		}

		private void SetCellsAlongAxis(int axis)
		{
		}
	}
}
