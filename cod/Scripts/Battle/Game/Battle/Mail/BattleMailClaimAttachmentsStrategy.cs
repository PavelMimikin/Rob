using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Global.Mail.Models;
using Models.Inventory.PickupLootObject;
using Models.Messages.Mail;
using Models.Models.EquipSlotModel;
using Models.Models.EquipSlotsModel;
using Models.Models.InventoryModel;
using Models.Models.Mail;
using Models.Models.PocketsModel;
using Models.References;
using Models.References.Inventory;

namespace Game.Battle.Mail
{
	public class BattleMailClaimAttachmentsStrategy : IMailClaimAttachmentsStrategy
	{
		private readonly BattleModeDescription _battleMode;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IInventoryModel _inventory;

		private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel;

		private readonly IEquipSlotsModel _equipSlotsModel;

		private readonly IPocketsModel _pocketsModel;

		private readonly HashSet<InventorySlotDescription> _claimedSlots;

		[TupleElementNames(new string[] { "Item", "Count" })]
		private readonly Dictionary<InventorySlotDescription, ValueTuple<InventoryItemDescription, int>> _reservedInventorySlots;

		private readonly List<MailClaimItemAttachmentCommand> _commandsBuffer;

		private readonly PickupLootResult _pickupLootResult;

		[TupleElementNames(new string[] { "Item", "Count" })]
		private readonly Dictionary<PocketSlotDescription, ValueTuple<InventoryItemDescription, int>> _reservedPocketSlots;

		private readonly HashSet<int> _reservedEquipSlots;

		private readonly List<IEquipSlotModel> _equipSlotModels;

		[TupleElementNames(new string[] { "Item", "Count" })]
		private readonly ValueTuple<InventoryItemDescription, int>[] _wasPockets;

		private ulong _wasOccupiedEquipSlots;

		public BattleMailClaimAttachmentsStrategy(BattleModeDescription battleMode, IBattleEntitiesModel battleEntitiesModel, IInventoryModel inventory, ChangedSlotsInventoryModel changedSlotsInventoryModel, IEquipSlotsModel equipSlotsModel, IPocketsModel pocketsModel)
		{
		}

		public bool CanClaimAttachmentsHere()
		{
			return false;
		}

		public bool CanClaimAttachmentsNow()
		{
			return false;
		}

		public bool InventoryChanged()
		{
			return false;
		}

		private bool UpdateEquipSlots()
		{
			return false;
		}

		private bool UpdatePockets()
		{
			return false;
		}

		private ValueTuple<InventoryItemDescription, int> GetPocketState(int index)
		{
			return default(ValueTuple<InventoryItemDescription, int>);
		}

		public bool BuildCommands(MailModel mail, out IReadOnlyList<MailClaimItemAttachmentCommand> commands)
		{
			commands = null;
			return false;
		}

		private bool FillCommands(InventoryItemDescription item, int amount, bool isCash, int itemIndex)
		{
			return false;
		}

		private bool TryClaimFootprint(InventoryItemDescription item, int anchorIndex)
		{
			return false;
		}

		private bool TryFindPocketSlot(InventoryItemDescription item, int amount, out PocketSlotDescription slotDescription, out int refilledAmount)
		{
			slotDescription = null;
			refilledAmount = default(int);
			return false;
		}
	}
}
