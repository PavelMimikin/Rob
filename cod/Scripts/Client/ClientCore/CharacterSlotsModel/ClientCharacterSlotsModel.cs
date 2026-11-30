using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.BattleCharacterSlots;
using Models.Models.CharacterSlotsModel;
using Models.References;

namespace ClientCore.CharacterSlotsModel
{
	public class ClientCharacterSlotsModel : ICharacterSlotsModel
	{
		private readonly Dictionary<long, BattleCharacterSlotModel> _slotByPublicId;

		private readonly Dictionary<int, BattleCharacterSlotModel> _slotByEntityId;

		[TupleElementNames(new string[] { "EntityId", "PublicId" })]
		private readonly Dictionary<BattleCharacterSlotModel, ValueTuple<int, long>> _idsBySlots;

		[TupleElementNames(new string[] { "EntityId", "PublicId" })]
		private readonly Dictionary<BattleCharacterSlotDescription, ValueTuple<int, long>> _idsBySlotDescription;

		public int Count { get; private set; }

		public BattleCharacterSlotModel this[int id]
		{
			get
			{
				return null;
			}
		}

		public void Remove(BattleCharacterSlotModel slotModel)
		{
		}

		public void Add(BattleCharacterSlotModel slotModel)
		{
		}

		public bool ContainsSlot(BattleCharacterSlotModel slot)
		{
			return false;
		}

		public bool TryGetIdsBySlot(BattleCharacterSlotModel slot, [TupleElementNames(new string[] { "EntityId", "PublicId" })] out ValueTuple<int, long> ids)
		{
			ids = default(ValueTuple<int, long>);
			return false;
		}

		public bool TryIdsBySlotDescription(BattleCharacterSlotDescription slot, [TupleElementNames(new string[] { "EntityId", "PublicId" })] out ValueTuple<int, long> ids)
		{
			ids = default(ValueTuple<int, long>);
			return false;
		}

		public bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model)
		{
			model = null;
			return false;
		}

		public bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model)
		{
			model = null;
			return false;
		}

		public bool TryGetPublicIdByEntityId(int entityId, out long publicId)
		{
			publicId = default(long);
			return false;
		}

		public bool TryGetEntityIdByPublicId(long publicId, out int entityId)
		{
			entityId = default(int);
			return false;
		}
	}
}
