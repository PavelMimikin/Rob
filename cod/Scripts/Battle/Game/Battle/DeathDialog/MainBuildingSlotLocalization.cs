using System;
using Core;
using Models.References.FirstAidCabinet;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	[Serializable]
	public class MainBuildingSlotLocalization
	{
		[field: SerializeField]
		public IdentifiedProperty<FirstAidCabinetSlotDescription> Slot { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
