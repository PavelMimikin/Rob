using UI;
using UnityEngine;

namespace Game.Global.ScheduleTooltip
{
	public class RealmScheduleDayRowView : MonoBehaviour
	{
		[field: SerializeField]
		public DateView DayLabel { get; private set; }

		[field: SerializeField]
		public RectTransform TimesParent { get; private set; }
	}
}
