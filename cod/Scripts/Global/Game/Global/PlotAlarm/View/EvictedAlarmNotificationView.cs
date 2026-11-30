using UI;
using UnityEngine;

namespace Game.Global.PlotAlarm.View
{
	public class EvictedAlarmNotificationView : MonoBehaviour, INotificationView
	{
		[SerializeField]
		private Animation _animation;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void Play()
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
