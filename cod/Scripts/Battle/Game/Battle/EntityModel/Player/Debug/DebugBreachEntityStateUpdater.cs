using ClientCore.DataModels;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.BreachStateEntity;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugBreachEntityStateUpdater : IUpdater
	{
		private readonly int _id;

		private readonly BreachStateEntityModel _breachStateEntityModel;

		private readonly IPositionModel _positionModel;

		private readonly IDataModels _dataModels;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GUIStyle _style;

		private readonly INow _serverNow;

		private bool _canUpdate;

		public DebugBreachEntityStateUpdater(int id, BreachStateEntityModel breachStateEntityModel, IPositionModel positionModel, BattleScreenView battleScreenView, TimeModel timeModel)
		{
		}

		private void OnDrawGizmos()
		{
		}

		public void Update()
		{
		}

		private void DrawLabel()
		{
		}
	}
}
