using System;
using System.Collections.Generic;
using Models.Data.Settlement;
using Models.Models.CollectionTableModel;
using Models.Models.CollectionTableSlot;
using Models.Models.EntityIdGenerator;
using Models.References.Builder;
using Models.References.Collection;
using Models.References.Location;

namespace Models.Utils.Extensions
{
	public static class CollectionTableExtensions
	{
		private static readonly Random _random;

		private static readonly HashSet<CollectionDescription> _lastSelectedCollections;

		private static readonly List<CollectionDescription> _actualCollections;

		public static void SetRandomCollection(CollectionTableSlotModel collectionSlotModel)
		{
		}

		public static void InitCollectionTableDescriptions(ICollectionTableModel collectionTableModel)
		{
		}

		public static void InitCollectionTableSlotDescription(CollectionTableSlotModel collectionTableSlotModel)
		{
		}

		public static CollectionTableEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator)
		{
			return null;
		}

		public static LocationCollectionTableDescription BuildLocationDescription(CollectionTableDescription description, OrientedPoint slotPoint, CollectionTableEntityIds entityIds)
		{
			return null;
		}

		public static bool IsCollectionTableSlotAvailable(ICollectionTableModel collectionTableModel, CollectionTableSlotDescription slot)
		{
			return false;
		}

		public static bool HasLootInside(ICollectionTableModel collectionTableModel)
		{
			return false;
		}

		public static int GetAssetsValue(ICollectionTableModel collectionTableModel)
		{
			return 0;
		}

		private static bool HasSomethingInCollection(CollectionTableSlotModel slotModel)
		{
			return false;
		}

		public static CollectionDescription GetNextCollection(CollectionTableSlotDescription collectionTableSlotDescription, CollectionTableSlotData data)
		{
			return null;
		}

		public static void SetLastSelectedCollection(CollectionTableSlotDescription collectionTableSlotDescription, CollectionTableSlotData data, CollectionDescription collectionDescription)
		{
		}
	}
}
