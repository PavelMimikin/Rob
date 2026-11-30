using System;
using System.Collections.Generic;
using Core;
using Game.Battle.Entities.Plot;
using Game.Battle.Target;
using Game.Locations;
using Models.References.Collection;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.CollectionTable
{
	public class CollectionTableView : MonoBehaviour, IRoomCulledView
	{
		[Serializable]
		public class CollectionTableSlotUpgradeContent
		{
			[field: SerializeField]
			public IdentifiedProperty<CollectionTableUpgradeSlotDescription> Slot { get; private set; }

			[field: SerializeField]
			public EnumStateElement<PlotUpgradeContentState> State { get; private set; }
		}

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public List<CollectionTableSlotUpgradeContent> SlotsUpgradeContents { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}
	}
}
