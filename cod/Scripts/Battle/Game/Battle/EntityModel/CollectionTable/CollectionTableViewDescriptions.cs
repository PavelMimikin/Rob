using Core;
using Game.Battle.Builder;
using Game.Battle.Entities.CollectionTable;
using Models.References.Collection;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CollectionTable
{
	public class CollectionTableViewDescriptions : ViewDescriptions<CollectionTableDescription, CollectionTableViewDescription>
	{
		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public GroupsOrderList GroupsOrder { get; private set; }

		[field: SerializeField]
		public CollectionTableUpgradeSlotViewDescriptions UpgradeSlotViewDescriptions { get; private set; }

		private void OnValidate()
		{
		}
	}
}
