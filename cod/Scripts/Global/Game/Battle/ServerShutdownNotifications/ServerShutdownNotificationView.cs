using System;
using UI;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.ServerShutdownNotifications
{
	public class ServerShutdownNotificationView : MonoBehaviour
	{
		public enum TimeState
		{
			StaticTime = 0,
			DynamicTime = 1
		}

		[SerializeField]
		private TextLabel<int> _timeStatic;

		[SerializeField]
		private TextLabel<int> _timeDynamic;

		[SerializeField]
		private TweenGroup _openAnimation;

		[SerializeField]
		private TweenGroup _closeAnimation;

		[SerializeField]
		private EnumStateElement<TimeState> _timeStateElement;

		[field: SerializeField]
		public StateGroup StateByDevice { get; private set; }

		public bool IsAnimationPlaying
		{
			get
			{
				return false;
			}
		}

		public void SetState(TimeState state)
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public void SetTime(TimeSpan timeSpan)
		{
		}
	}
}
