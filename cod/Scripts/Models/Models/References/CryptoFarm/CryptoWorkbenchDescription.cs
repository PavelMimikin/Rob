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

namespace Models.References.CryptoFarm
{
	[BinarySerializable]
	public class CryptoWorkbenchDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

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
		private readonly int _003CVideoCardSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSpeedupSlotsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCoolingSlotsCount_003Ek__BackingField;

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

		public int VideoCardSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CVideoCardSlotsCount_003Ek__BackingField;
			}
		}

		public int SpeedupSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupSlotsCount_003Ek__BackingField;
			}
		}

		public int CoolingSlotsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCoolingSlotsCount_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, Vector3 interactPoint, InteractDescription interactDescription, Vector3 spawnLootPoint, IReadOnlyList<OBB> obbs, int videoCardSlotsCount, int speedupSlotsCount, int coolingSlotsCount)
			: base(null, 0)
		{
		}
	}
}
