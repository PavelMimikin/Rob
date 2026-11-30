using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;

namespace Game.Battle.Ui
{
	public class TipPanelView : MonoBehaviour
	{
		[SerializeField]
		private Image Frame;

		[SerializeField]
		private TweenAnimation FrameNewStar;

		[SerializeField]
		private Image FullFrame;

		[SerializeField]
		private TweenAnimation BecomeRobberAnimation;

		public void SetFrame(bool value)
		{
		}

		public void SetFrameAnim(bool value)
		{
		}

		public void SetFullFrame(bool value)
		{
		}

		public void SetBecomeRobberAnim(bool value)
		{
		}
	}
}
