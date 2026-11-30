using System.Numerics;
using Core.Pool;
using Core.Updater;
using Game.Shared.Models.Screens;
using Models.Models.BattleCharacter;
using Models.Models.PositionModel;

namespace Game.Battle.Inventory
{
	public class ResetDialogByDistanceUpdater : UpdaterPoolItem, IUpdater
	{
		private IPositionModel _characterPositionModel;

		private IPositionModel _targetPositionModel;

		private IScreenModel _screenModel;

		private float _sqrDistance;

		public ResetDialogByDistanceUpdater Init(BattleCharacterModel characterModel, IScreenModel screenModel, Vector3 position, float sqrDistance)
		{
			return null;
		}

		public ResetDialogByDistanceUpdater Init(BattleCharacterModel characterModel, IScreenModel screenModel, IPositionModel positionModel, float sqrDistance)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
