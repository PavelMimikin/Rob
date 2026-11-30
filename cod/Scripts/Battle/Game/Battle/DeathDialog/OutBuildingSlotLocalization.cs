using System;
using Core;
using Models.References.Builder;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	[Serializable]
	public class OutBuildingSlotLocalization
	{
		[field: SerializeField]
		public IdentifiedProperty<OutbuildingSlotDescription> Slot { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
