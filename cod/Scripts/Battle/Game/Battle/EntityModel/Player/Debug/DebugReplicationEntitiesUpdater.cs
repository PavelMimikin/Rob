using System.Numerics;
using ClientCore.DataModels;
using Core.Updater;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugReplicationEntitiesUpdater : IUpdater
	{
		private readonly IDataModels _dataModels;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly GUIStyle _style;

		public DebugReplicationEntitiesUpdater(IDataModels dataModels, IBattleEntitiesModel battleEntitiesModel, BattleScreenView battleScreenView)
		{
		}

		private void OnDrawGizmos()
		{
		}

		public void Update()
		{
		}

		private void DrawEntity(int entityId, Vector3 position, string entityType)
		{
		}

		private void DrawEntity(int entityId, Vector3 position, string entityType)
		{
		}

		private void DrawLabel(Vector3 textPosition, int entityId, string entityType)
		{
		}
	}
}
