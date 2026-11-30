using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Targets;
using Models.Models.FirstAidCabinet;

namespace Game.Battle.EntityModel.FirstAidCabinet
{
	public class FirstAidCabinetTargetProvider : TargetProvider
	{
		private readonly FirstAidCabinetTargetActions _actions;

		private readonly BattleModel _battleModel;

		private readonly UnavailableTargetActionsKeys _unavailable;

		private readonly int _modelEntityId;

		public FirstAidCabinetTargetProvider(FirstAidCabinetTargetActions actions, FirstAidCabinetModel firstAidCabinetModel, BattleModel battleModel, UnavailableTargetActionsKeys unavailable)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
