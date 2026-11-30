using System;
using UI;
using UnityEngine;

namespace Game.Global.Clan.ProtectionSchedule
{
	public class ProtectionScheduleTooltipView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<TimeSpan> RealTimeLabel { get; private set; }

		[field: SerializeField]
		public RectTransform TimePanelsParent { get; private set; }
	}
}
