using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.DefenseBlock;
using UnityEngine;

namespace Game.Battle.Entities.DefenseBlock
{
	public class DefenseBlockActiveMarkerUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Markers3DModel _markers3DModel;

		private readonly DefenseBlockPublicModel _defenseBlock;

		private readonly Vector3 _position;

		private readonly INow _now;

		private Marker3DModel _repairMarker;

		private bool _isActive;

		public DefenseBlockActiveMarkerUpdater(BattleModel battleModel, DefenseBlockPublicModel defenseBlock, Vector3 position, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void CreateMarker()
		{
		}

		private void RemoveMarker()
		{
		}
	}
}
