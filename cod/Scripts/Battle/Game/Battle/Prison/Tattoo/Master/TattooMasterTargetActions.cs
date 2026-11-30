using System.Runtime.CompilerServices;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Models.References.Tattoo;
using UnityEngine.Localization;

namespace Game.Battle.Prison.Tattoo.Master
{
	public class TattooMasterTargetActions
	{
		private readonly ClientCodexModel _clientCodexModel;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly LocationTattooUnlockDescription _tattooUnlockDescription;

		private readonly TattooMasterView _view;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly LocalizedString _targetName;

		[CompilerGenerated]
		private readonly TargetAction _003CTattooAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CTalkAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRenameAction_003Ek__BackingField;

		public TargetAction TattooAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooAction_003Ek__BackingField;
			}
		}

		public TargetAction TalkAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTalkAction_003Ek__BackingField;
			}
		}

		public TargetAction RenameAction
		{
			[CompilerGenerated]
			get
			{
				return _003CRenameAction_003Ek__BackingField;
			}
		}

		public TattooMasterTargetActions(GlobalModel globalModel, BattleModel battleModel, ClientCodexModel clientCodexModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationTattooUnlockDescription tattooUnlockDescription, TattooMasterView view)
		{
		}

		private void OpenDialogAction()
		{
		}

		private void OpenRenameDialog()
		{
		}

		private void Talk()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id)
		{
		}
	}
}
