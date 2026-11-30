using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.Notification
{
	public class PercentBuffNotificationView : PersonalNotificationView
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		private TextLabel<float> _buffLabel;

		public void SetMessage(string text, float buffAmount, Sprite sprite)
		{
		}
	}
}
