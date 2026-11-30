using UI;
using UnityEngine;

namespace Game.Global
{
	public class SwitchRealmLocalization : ScriptableObject
	{
		[field: SerializeField]
		public Text InputStringInvalidLength { get; private set; }

		[field: SerializeField]
		public Text<int> InvalidRealm { get; private set; }

		[field: SerializeField]
		public Text RealmIdPlaceholder { get; private set; }

		[field: SerializeField]
		public Text FindRealmByIdUnexpectedError { get; private set; }

		[field: SerializeField]
		public Text FindRealmByIdCooldown { get; private set; }

		[field: SerializeField]
		public Text RefreshRealmsCooldown { get; private set; }

		[field: SerializeField]
		public Text OldRealmTooltipTitle { get; private set; }

		[field: SerializeField]
		public Text<System.TimeSpan>.ReadOnly OldRealmTooltipDescription { get; private set; }

		[field: SerializeField]
		public Text CurrentRealmTooltipTitle { get; private set; }

		[field: SerializeField]
		public Text CurrentRealmTooltipDescription { get; private set; }

		[field: SerializeField]
		public Text RegionSwitchDialogTitle { get; private set; }

		[field: SerializeField]
		public Text RegionSwitchInPrisonOnlyWarning { get; private set; }

		[field: SerializeField]
		public Text RegionSwitchProcessingDescription { get; private set; }

		[field: SerializeField]
		public Text<string, string>.ReadOnly NewRealmCreatedNotification { get; private set; }
	}
}
