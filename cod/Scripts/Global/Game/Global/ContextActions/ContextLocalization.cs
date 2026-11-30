using UI;
using UnityEngine;

namespace Game.Global.ContextActions
{
	public class ContextLocalization : ScriptableObject
	{
		[field: SerializeField]
		public Text ReportContextAction { get; private set; }

		[field: SerializeField]
		public Text<long>.ReadOnly ReportContextActionWithCooldown { get; private set; }

		[field: SerializeField]
		public Text ReportWasSentNotification { get; private set; }

		[field: SerializeField]
		public Text ReportHasCooldownNotification { get; private set; }
	}
}
