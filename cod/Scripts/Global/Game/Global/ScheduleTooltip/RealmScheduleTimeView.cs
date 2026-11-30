using System;
using UI;
using UnityEngine;

namespace Game.Global.ScheduleTooltip
{
	public class RealmScheduleTimeView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<TimeSpan> TimeLabel { get; private set; }
	}
}
