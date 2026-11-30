using System;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace Game.Battle.Ui
{
	public class MinSecTimerView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _timerLocalizeStringEvent;

		private Variable<int> _minutes;

		private Variable<int> _seconds;

		private Variable<int> _totalSeconds;

		public void SetTime(TimeSpan time, bool ceilTotalSeconds = false)
		{
		}

		public void Clear()
		{
		}
	}
}
