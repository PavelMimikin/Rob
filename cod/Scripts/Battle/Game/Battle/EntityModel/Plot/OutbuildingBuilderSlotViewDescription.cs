using System;
using Core;
using Game.Battle.Builder;
using Models.References.Builder;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot
{
	[Serializable]
	public class OutbuildingBuilderSlotViewDescription
	{
		[field: SerializeField]
		public IdentifiedProperty<OutbuildingSlotDescription> Identified { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription CompoundWallSlot { get; private set; }
	}
}
