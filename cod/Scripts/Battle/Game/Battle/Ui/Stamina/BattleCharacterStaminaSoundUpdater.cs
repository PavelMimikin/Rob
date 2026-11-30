using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStamina;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Ui.Stamina
{
	public class BattleCharacterStaminaSoundUpdater : IUpdater
	{
		private readonly BattleCharacterStaminaModel _model;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly ISetNow _now;

		private readonly BattleStaminaViewDescription _battleStaminaViewDescription;

		private readonly GameObject _emitter;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		private bool _isLow;

		private bool _isZero;

		public BattleCharacterStaminaSoundUpdater(BattleCharacterModel serverModel, ISetNow now, BattleStaminaViewDescription battleStaminaViewDescription, GameObject emitter, BattleCharacterViewDescription battleCharacterViewDescription, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
