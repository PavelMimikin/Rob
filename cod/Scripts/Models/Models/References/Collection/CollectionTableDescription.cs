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

namespace Models.References.Collection
{
	[BinarySerializable]
	public class CollectionTableDescription : MyEnumItem
	{
		public Func<InventoryItemDescription> InventoryItemFunc;

		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CRewardPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CRewardInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLootSpawnPoint_003Ek__BackingField;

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

		public IReadOnlyList<OBB> Obbs
		{
			[CompilerGenerated]
			get
			{
				return _003CObbs_003Ek__BackingField;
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

		public Vector3 RewardPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardPosition_003Ek__BackingField;
			}
		}

		public Vector3 RewardInteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardInteractPoint_003Ek__BackingField;
			}
		}

		public Vector3 LootSpawnPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CLootSpawnPoint_003Ek__BackingField;
			}
		}

		public CollectionTableDescription(string id, int index, Func<InventoryItemDescription> inventoryItemFunc, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Vector3 interactPoint, InteractDescription interactDescription, Vector3 rewardPosition, Vector3 rewardInteractPoint, Vector3 lootSpawnPoint)
			: base(null, 0)
		{
		}
	}
}
