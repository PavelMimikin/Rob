using Core;
using Core.Updater;
using Game.Targets;
using Models.Models.CharacterHideObjectState;

namespace Game.Battle.HideObject
{
	public class DisableTargetInHideObjectUpdater : IUpdater
	{
		private readonly CharacterHideObjectStateModel _hideObjectStateModel;

		private readonly TargetModel _targetModel;

		private bool _isHidden;

		public DisableTargetInHideObjectUpdater(CharacterHideObjectStateModel hideObjectStateModel, TargetModel targetModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
