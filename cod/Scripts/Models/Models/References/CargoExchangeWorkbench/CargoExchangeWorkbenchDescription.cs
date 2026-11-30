using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.CargoOpenWorkbench;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CargoExchangeWorkbench
{
	[BinarySerializable]
	public class CargoExchangeWorkbenchDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBaseSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSpeedupUpgradeSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CAdditionalSlotUpgradeSlotsCount_003Ek__BackingField;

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
		private readonly Func<CargoWorkbenchTypeDescription> _003CWorkbenchTypeFunc_003Ek__BackingField;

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

		public int BaseSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseSlotsCount_003Ek__BackingField;
			}
		}

		public int SpeedupUpgradeSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupUpgradeSlotsCount_003Ek__BackingField;
			}
		}

		public int AdditionalSlotUpgradeSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlotUpgradeSlotsCount_003Ek__BackingField;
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

		public CargoExchangeWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, int baseSlotsCount, int speedupUpgradeSlotsCount, int additionalSlotUpgradeSlotsCount, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, Func<CargoWorkbenchTypeDescription> workbenchTypeFunc)
			: base(null, 0)
		{
		}
	}
}
