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

namespace Models.References.CargoChargeWorkbench
{
	[BinarySerializable]
	public class CargoChargeWorkbenchDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchTypeDescription> _003CWorkbenchTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCargoInventorySlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTickPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanCollectChargedCargoReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCollectChargedCargoRewardTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSpawnLootPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> _003CAvailableSpeedupUpgradeSlotsLazy_003Ek__BackingField;

		public Func<CargoChargeWorkbenchTypeDescription> WorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchTypeDescription WorkbenchType
		{
			get
			{
				return null;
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

		public InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public int CargoInventorySlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventorySlotsCount_003Ek__BackingField;
			}
		}

		public long TickPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CTickPeriod_003Ek__BackingField;
			}
		}

		public bool CanCollectChargedCargoReward
		{
			[CompilerGenerated]
			get
			{
				return _003CCanCollectChargedCargoReward_003Ek__BackingField;
			}
		}

		public long CollectChargedCargoRewardTime
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectChargedCargoRewardTime_003Ek__BackingField;
			}
		}

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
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

		public IReadOnlyList<OBB> Obbs
		{
			[CompilerGenerated]
			get
			{
				return _003CObbs_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> AvailableSpeedupUpgradeSlotsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableSpeedupUpgradeSlotsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> AvailableSpeedupUpgradeSlots
		{
			get
			{
				return null;
			}
		}

		public CargoChargeWorkbenchDescription(string id, int index, Func<CargoChargeWorkbenchTypeDescription> workbenchTypeFunc, Func<InventoryItemDescription> inventoryItemFunc, int cargoInventorySlotsCount, long tickPeriod, bool canCollectChargedCargoReward, long collectChargedCargoRewardTime, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, Lazy<IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> availableSpeedupUpgradeSlotsLazy)
			: base(null, 0)
		{
		}
	}
}
