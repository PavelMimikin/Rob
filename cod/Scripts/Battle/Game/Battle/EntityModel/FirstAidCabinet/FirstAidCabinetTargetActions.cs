using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.FirstAidCabinet;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.FirstAidCabinet
{
	public class FirstAidCabinetTargetActions
	{
		private readonly FirstAidCabinetModel _firstAidCabinetModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly PersonalNotificationModel _notification;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003CHeal_003Ek__BackingField;

		public TargetAction Heal
		{
			[CompilerGenerated]
			get
			{
				return _003CHeal_003Ek__BackingField;
			}
		}

		public FirstAidCabinetTargetActions(GlobalModel globalModel, FirstAidCabinetModel firstAidCabinetModel, BattleInputModel battleInputModel, ClientCodexModel clientCodexModel, BattleScreenContent battleScreenContent)
		{
		}

		private void OnHeal()
		{
		}

		private void StartHeal()
		{
		}

		private void InvalidNotification(LocalizedString term, PersonalNotificationActionIds id)
		{
		}
	}
}
