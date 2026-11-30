using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.BreakableCollider;
using Game.Battle.Target;
using Game.Battle.Use;
using Game.Targets;
using Models.Models.BreakableCollider;
using Models.Models.BreakableColliderSet;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderTargetProvider : TargetProvider
	{
		private readonly BreakableColliderTargetActions _targetActions;

		private readonly BreakableColliderSetModel _breakableColliderSetModel;

		private readonly BreakableColliderModel _breakableColliderModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _index;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly UseHintViewDescription _useHintViewDescription;

		private ITargetAction _previousAction;

		public BreakableColliderTargetProvider(BreakableColliderTargetActions targetActions, BreakableColliderSetModel breakableColliderSetModel, BreakableColliderModel breakableColliderModel, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, UseHintViewDescription useHintViewDescription)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}

		private void SetAlarmPictogram()
		{
		}
	}
}
