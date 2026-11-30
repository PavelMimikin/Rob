using System;
using Game.Battle.Markers.Views;
using TMPro;
using UI;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.View.Components
{
	public class TimerMarker3DViewComponent : MarkerTimerView
	{
		[SerializeField]
		private TMP_Text _timerText;

		[SerializeField]
		private TextLabel<TimeSpan> _timer;

		public override void SetTime(long timeMs)
		{
		}

		public override void SetColor(Color value)
		{
		}

		private void SetTime(TimeSpan value)
		{
		}
	}
}
