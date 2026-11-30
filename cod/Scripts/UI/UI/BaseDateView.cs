using System;
using TMPro;
using UnityEngine;

namespace UI
{
	public abstract class BaseDateView : MonoBehaviour
	{
		[SerializeField]
		protected TextMeshProUGUI _date;

		public abstract void Set(DateTime date);

		public abstract void Set(long milliseconds);

		public void Set(long milliseconds, TimeSetDescription.TimeFormat format)
		{
		}

		public void Set(TimeSpan timeSpan, TimeSetDescription.TimeFormat format)
		{
		}

		private void SetTimerText(ReadOnlySpan<char> timerText)
		{
		}
	}
}
