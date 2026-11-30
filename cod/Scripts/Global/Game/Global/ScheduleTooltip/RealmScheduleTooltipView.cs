using UnityEngine;
using Utils.UiState;

namespace Game.Global.ScheduleTooltip
{
	public class RealmScheduleTooltipView : MonoBehaviour
	{
		public enum RealmScheduleState
		{
			Empty = 0,
			HasSchedule = 1
		}

		[field: SerializeField]
		public RealmScheduleDayRowView[] DayRows { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(RealmScheduleState))]
		public EnumStateElement<RealmScheduleState> ScheduleState { get; private set; }
	}
}
