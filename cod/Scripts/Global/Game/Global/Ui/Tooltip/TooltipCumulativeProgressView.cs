using UI;
using UnityEngine;

namespace Game.Global.UI.Tooltip
{
	public class TooltipCumulativeProgressView : MonoBehaviour
	{
		[SerializeField]
		private SlicedFilledImage _progressBar;

		[SerializeField]
		private TextLabel<int, int> _progressText;

		public void SetProgress(int current, int max)
		{
		}
	}
}
