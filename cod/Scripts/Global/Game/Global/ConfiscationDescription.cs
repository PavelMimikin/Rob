using UI;
using UnityEngine;

namespace Game.Global
{
	public class ConfiscationDescription : ScriptableObject
	{
		[Header("Popup")]
		public ConfiscationPopupTime[] PopupTime;

		[TimestampToDateTime]
		public int PopupCriticalTime;

		[Header("Notification")]
		public ConfiscationPopupTime[] NotificationTime;

		[Header("Final countdown")]
		[Tooltip("Секунды до конфискации, с которых показывается числовой отсчёт")]
		public int FinalCountdownSeconds;

		[Tooltip("За сколько секунд до числового отсчёта показывается текст")]
		public int FinalMessageLeadSeconds;
	}
}
