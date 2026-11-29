using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.DefenseBlock;

public class PlotDefenseBlockTargetActions
{
	private readonly PersonalNotificationModel _personalNotificationModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	private readonly ObserverRequestModel _observerRequestModel;

	private readonly BattleInputModel _battleInput;

	private readonly ClientCodexModel _clientCodexModel;

	private readonly int _privateDefenseBlockId;

	private readonly int _publicDefenseBlockId;

	public TargetAction ModifyAction { get; }

	public TargetAction RaidAction { get; }

	public TargetAction RepairAction { get; }

	public PlotDefenseBlockTargetActions(GlobalModel globalModel, LocalizationKeys localizationKeys, BattleScreenContent battleScreenContent, BattleModel battleModel, int privateDefenseBlockId, int publicDefenseBlockId)
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}

	private void OpenDefenseBlockModification()
	{
	}

	private void Raid()
	{
	}

	private void Repair()
	{
	}
}
