using Kefir.InspectorAttributes;
using UI;
using UnityEngine;

namespace Game.Global.Prison
{
	[CreateAssetMenu(fileName = "PrisonLocalization", menuName = "ScriptableObjects/PrisonLocalization")]
	public class PrisonLocalization : ScriptableObject
	{
		[field: Header("Surrender Dialog")]
		[field: SerializeField]
		public Text SurrenderToFedsDialogTitle { get; private set; }

		[field: SerializeField]
		public Text SurrenderToFedsDialogDescription { get; private set; }

		[field: SerializeField]
		public Text SurrenderToFedsDialogLostMailRewardsWarning { get; private set; }

		[field: Header("Rename")]
		[field: SerializeField]
		public Text RenameTargetAction { get; private set; }

		[field: SerializeField]
		public Text RenameDialogTitle { get; private set; }

		[field: SerializeField]
		public Text RenameSucceededNotification { get; private set; }

		[field: SerializeField]
		public Text RenameFailedNotification { get; private set; }

		[field: Header("Accusation Dialog")]
		[field: SerializeField]
		[field: TooltipIcon("Срок урезан общим лимитом, {0} — лимит", null)]
		public Text<int>.ReadOnly AccusationTotalTermLimitHint { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Срок урезан дневным лимитом, {0} — лимит", null)]
		public Text<int>.ReadOnly AccusationDailyTermLimitHint { get; private set; }
	}
}
