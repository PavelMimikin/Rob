using Core.Updater;
using Game.Battle.Inputs;
using Game.Targets;

namespace Game.Battle.Player
{
	public class UseInputUpdater : IUpdater
	{
		private readonly InputModel _useInputModel;

		private readonly TargetModel _targetModel;

		private readonly InputModel _backInputModel;

		public UseInputUpdater(InputModel useInputModel, TargetModel targetModel, InputModel backInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
