using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers;
using Models.Models.DefenseBlock;
using UnityEngine;

namespace Game.Battle.Entities.DefenseBlock
{
	public class DefenseBlockRaidOverlayMarker : IUpdater
	{
		private enum OverlayRaidState
		{
			None = 0,
			PartiallyRaided = 1,
			Raided = 2
		}

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly MarkersModel _markersModel;

		private readonly DefenseBlockPublicModel _defenseBlock;

		private readonly DefenseBlockModel _defenseBlockModel;

		private readonly Vector3 _position;

		private readonly INow _now;

		private IMarkerModel _currentMarker;

		private OverlayRaidState _state;

		public DefenseBlockRaidOverlayMarker(BattleModel battleModel, DefenseBlockPublicModel defenseBlock, DefenseBlockModel defenseBlockModel, Vector3 position, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void CreateMarker(Marker marker)
		{
		}

		private void TryRemoveMarker()
		{
		}

		private OverlayRaidState GetState()
		{
			return OverlayRaidState.None;
		}
	}
}
