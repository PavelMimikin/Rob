using System.Collections.Generic;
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

namespace Game.Battle.Mail;

public class BattleMailClaimAttachmentsStrategy : IMailClaimAttachmentsStrategy
{
	private readonly BattleModeDescription _battleMode;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly IInventoryModel _inventory;

	private readonly ChangedSlotsInventoryModel _changedSlotsInventoryModel;

	private readonly IEquipSlotsModel _equipSlotsModel;

	private readonly IPocketsModel _pocketsModel;

	private readonly HashSet<InventorySlotDescription> _claimedSlots;

	private readonly Dictionary<InventorySlotDescription, (InventoryItemDescription Item, int Count)> _reservedInventorySlots;

	private readonly List<MailClaimItemAttachmentCommand> _commandsBuffer;

	private readonly PickupLootResult _pickupLootResult;

	private readonly Dictionary<PocketSlotDescription, (InventoryItemDescription Item, int Count)> _reservedPocketSlots;

	private readonly HashSet<int> _reservedEquipSlots;

	private readonly List<IEquipSlotModel> _equipSlotModels;

	private readonly (InventoryItemDescription Item, int Count)[] _wasPockets;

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

	private (InventoryItemDescription, int) GetPocketState(int index)
	{
		return default;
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
		refilledAmount = default;
		return false;
	}
}
