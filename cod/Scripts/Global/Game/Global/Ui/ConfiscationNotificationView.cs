using UI;
using UnityEngine;

namespace Game.Global.UI
{
	public class ConfiscationNotificationView : MonoBehaviour, INotificationView
	{
		[field: SerializeField]
		private TextLabel<int> Time { get; set; }

		[field: SerializeField]
		private Animation Animation { get; set; }

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void SetMessage(long time)
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void Reset()
		{
		}
	}
}
