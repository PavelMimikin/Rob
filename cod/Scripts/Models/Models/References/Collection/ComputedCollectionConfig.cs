using System.Collections.Generic;
using Models.Models;
using Models.References.Cargo;

namespace Models.References.Collection
{
	public class ComputedCollectionConfig
	{
		private readonly Dictionary<CargoDescription, CollectionDescription> _collectionByCargo;

		private readonly Dictionary<CollectionTableUpgradeSlotDescription, CollectionTableSlotDescription> _slotsByUpgrades;

		public IReadOnlyDictionary<CargoDescription, CollectionDescription> CollectionByCargo
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, CollectionTableSlotDescription> SlotsByUpgrades
		{
			get
			{
				return null;
			}
		}

		public ComputedCollectionConfig(global::Models.Models.References references)
		{
		}
	}
}
