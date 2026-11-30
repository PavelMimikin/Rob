using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoOpenWorkbench
{
	[BinarySerializable]
	public class CargoOpenWorkbenchDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSpawnLootPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003CWorkbenchTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> _003CAdditionalSlotUpgradesLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> _003CAvailableSpeedupUpgradeSlotsLazy_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Obbs
		{
			[CompilerGenerated]
			get
			{
				return _003CObbs_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> InventoryItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemFunc_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public Vector3 SpawnLootPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnLootPoint_003Ek__BackingField;
			}
		}

		public int SlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotsCount_003Ek__BackingField;
			}
		}

		public Func<CargoWorkbenchTypeDescription> WorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoWorkbenchTypeDescription WorkbenchType
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlotUpgradesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> AdditionalSlotUpgrades
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> AvailableSpeedupUpgradeSlotsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableSpeedupUpgradeSlotsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> AvailableSpeedupUpgradeSlots
		{
			get
			{
				return null;
			}
		}

		public CargoOpenWorkbenchDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, int slotsCount, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc, Lazy<IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> additionalSlotUpgradesLazy, Lazy<IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> availableSpeedupUpgradeSlotsLazy)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetInventoryItem()
		{
			return null;
		}
	}
}
