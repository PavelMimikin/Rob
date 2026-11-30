using System;
using UI;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui.Alarm
{
	public class DeferredAlarmView : MonoBehaviour
	{
		[SerializeField]
		private TweenGroup _showAnim;

		[SerializeField]
		private TweenGroup _hideAnim;

		[SerializeField]
		private StateElementBase _visibleState;

		private bool _needHide;

		private const int _hide = 0;

		private const int _visible = 1;

		[field: SerializeField]
		public TextLabel<TimeSpan> Timer { get; private set; }

		public bool IsActive { get; private set; }

		public void SetActive(bool isActive)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
