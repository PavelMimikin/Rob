using Core;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.ArrestTarget;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterArrestedVisibleModelUpdater : IUpdater
	{
		private readonly CharacterClientModel _characterClientModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		private readonly INow _now;

		private bool _isHidden;

		public CharacterArrestedVisibleModelUpdater(CharacterClientModel characterClientModel, ArrestTargetModel arrestTargetModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
