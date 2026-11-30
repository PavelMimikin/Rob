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

namespace Models.References.CargoProductionWorkbench
{
	[BinarySerializable]
	public class CargoProductionWorkbenchDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInputInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3[] _003CInteractPointSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSpawnLootPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CResultTickDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CResultTickCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> _003CAvailableResultWeightsUpgradeSlotsLazy_003Ek__BackingField;

		public Func<InventoryItemDescription> InventoryItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription InventoryItem
		{
			get
			{
				return null;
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

		public Vector3 InputInteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInputInteractPoint_003Ek__BackingField;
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

		public Vector3[] InteractPointSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPointSlots_003Ek__BackingField;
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

		public long ResultTickDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CResultTickDuration_003Ek__BackingField;
			}
		}

		public int ResultTickCount
		{
			[CompilerGenerated]
			get
			{
				return _003CResultTickCount_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> AvailableResultWeightsUpgradeSlotsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableResultWeightsUpgradeSlotsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> AvailableResultWeightsUpgradeSlots
		{
			get
			{
				return null;
			}
		}

		public int ResultCargoSlotsCount
		{
			get
			{
				return 0;
			}
		}

		public CargoProductionWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 inputInteractPoint, InteractDescription interactDescription, Vector3[] interactPointSlots, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, long resultTickDuration, int resultTickCount, Lazy<IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> availableResultWeightsUpgradeSlotsLazy)
			: base(null, 0)
		{
		}
	}
}
