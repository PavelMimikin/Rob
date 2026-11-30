using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Localization
{
	public class RaidLocalization : ScriptableObject
	{
		[field: SerializeField]
		public LocalizedString DecoderName { get; private set; }

		[field: Header("Dialog Tooltip")]
		[field: SerializeField]
		public LocalizedString DefenseBlockTooltipHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString DefenseBlockTooltipDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString DefenseBlockTooltipBasicProtection { get; private set; }

		[field: SerializeField]
		public LocalizedString DefenseBlockTooltipAdditionalProtection { get; private set; }

		[field: SerializeField]
		public LocalizedString DefenseBlockTooltipBuildingProtection { get; private set; }
	}
}
