using Game.Battle.Entities.Npc;
using Game.Battle.Laptop;
using Game.Battle.Target;
using Game.Battle.TraderInventory;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot;

public class LaptopTargetActions : IPlotInteractiveActions
{
	private readonly LocalizedString _name;

	private readonly LaptopViewDescriptions _laptopViewDescriptions;

	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly LaptopDialogModel _laptopDialogModel;

	private readonly TraderInventoryModel _traderInventoryModel;

	private readonly ClientCodexModel _clientCodexModel;

	private readonly LaptopDialogView.DialogType _type;

	public TargetAction UseAction { get; }

	public LaptopTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleNpcModel battleNpcModel, BattleScreenContent battleScreenContent, LocalizedString tip, LaptopDialogView.DialogType type)
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void OpenLaptopDialog()
	{
	}
}
