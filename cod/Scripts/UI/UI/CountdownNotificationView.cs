using TMPro;
using UnityEngine;
using Utils.TweenAnimation;

namespace UI
{
	public class CountdownNotificationView : MonoBehaviour
	{
		[SerializeField]
		private TweenGroup _tween;

		[SerializeField]
		private TextMeshProUGUI _text;

		private int _sec;

		public void SetSecondsRemain(int sec)
		{
		}
	}
}
