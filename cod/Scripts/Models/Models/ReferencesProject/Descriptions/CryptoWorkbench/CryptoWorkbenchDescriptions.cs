using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.CryptoFarm;
using Models.References.Interact;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CryptoWorkbench
{
	public static class CryptoWorkbenchDescriptions
	{
		private static readonly Enum<CryptoWorkbenchDescription> _enum;

		[CompilerGenerated]
		private static readonly CryptoWorkbenchDescription _003CWorkbench1_003Ek__BackingField;

		public static ReadOnlyEnum<CryptoWorkbenchDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CryptoWorkbenchDescription Workbench1
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbench1_003Ek__BackingField;
			}
		}

		private static CryptoWorkbenchDescription New(Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, OBB[] obbs, int videoCardSlotsCount, int speedupSlotsCount, int coolingSlotsCount)
		{
			return null;
		}
	}
}
