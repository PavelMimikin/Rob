using Core;
using Models.References.Cop;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	public class CopPresetViewDescriptions : ViewDescriptions<CopPresetDescription, CopPresetViewDescription>
	{
		[field: SerializeField]
		public Text RespawnVehicleTitle { get; private set; }

		[field: SerializeField]
		public Text RespawnVehicleDescription { get; private set; }

		[field: SerializeField]
		public Text SwitchPaidPresetTitle { get; private set; }

		[field: SerializeField]
		public Text SwitchgPaidPresetDescription { get; private set; }

		[field: SerializeField]
		public Text SwitchToCitizenConfirmationTitle { get; private set; }

		[field: SerializeField]
		public Text SwitchToCitizenConfirmationDescription { get; private set; }

		[field: SerializeField]
		public Text SwitchToCitizenPartyConfirmationDescription { get; private set; }

		[field: SerializeField]
		public Text PresetChangeTooltip { get; private set; }
	}
}
