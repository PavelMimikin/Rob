using Core.Updater;
using Game.Targets;

namespace Game.Battle.Target
{
	public class SelectTargetActionItemInputUpdater : IUpdater
	{
		private readonly TargetModel _targetModel;

		private readonly InputActions.BattleActions _inputActions;

		public SelectTargetActionItemInputUpdater(TargetModel targetModel, InputActions.BattleActions inputActions)
		{
		}

		public void Update()
		{
		}
	}
}
