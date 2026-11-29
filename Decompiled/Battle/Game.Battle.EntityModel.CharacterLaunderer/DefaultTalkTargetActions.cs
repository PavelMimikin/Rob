using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CharacterLaunderer;

public class DefaultTalkTargetActions
{
	private readonly BattleModel _battleModel;

	private readonly GlobalModel _globalModel;

	private readonly LocalizedString _targetName;

	private readonly int _entityId;

	private readonly TalkViewDescriptions _talkViewDescriptions;

	private readonly TalkDescription _talk;

	private readonly TalkDialogSceneView _talkDialogSceneView;

	public TargetAction TalkAction { get; }

	public DefaultTalkTargetActions(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, int entityId, LocalizedString targetName, TalkDescription talkDescription, TalkDialogSceneView talkDialogSceneView)
	{
	}

	private void Talk()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
