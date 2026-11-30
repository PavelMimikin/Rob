using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.PersonalRepository
{
	public class PersonalRepositoryTargetActions
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		[CompilerGenerated]
		private readonly TargetAction _003COpenAction_003Ek__BackingField;

		public TargetAction OpenAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenAction_003Ek__BackingField;
			}
		}

		public PersonalRepositoryTargetActions(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent)
		{
		}

		private void Open()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
