using UI;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Realm.Notifications.Views
{
	public class NewSettlementsUnlockedNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private TweenGroup _tweenGroup;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void Show()
		{
		}

		private void Update()
		{
		}

		public void Reset()
		{
		}
	}
}
