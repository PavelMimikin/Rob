using Core.Updater;
using Models.Models.ArrestTarget;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Hit
{
	public class BattleCharacterDebugHitsViewUpdater : IUpdater
	{
		private readonly Vector3 _markerSize;

		private readonly BattleCharacterHitsModel _hitsModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly ArrestTargetModel _arrestTargetModel;

		public BattleCharacterDebugHitsViewUpdater(BattleCharacterHitsModel hitsModel, IBattleCharacterStateModel stateModel, ArrestTargetModel arrestTargetModel)
		{
		}

		public void Update()
		{
		}
	}
}
