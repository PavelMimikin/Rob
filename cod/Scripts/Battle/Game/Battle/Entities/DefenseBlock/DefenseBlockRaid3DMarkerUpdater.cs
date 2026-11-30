using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.DefenseBlock;
using UnityEngine;

namespace Game.Battle.Entities.DefenseBlock
{
	public class DefenseBlockRaid3DMarkerUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Markers3DModel _markers3DModel;

		private readonly DefenseBlockPublicModel _defenseBlock;

		private readonly Vector3 _position;

		private readonly BattleScreenContent _battleScreenContent;

		private readonly DefenseBlockModel _defenseBlockModel;

		private readonly HashSet<Collider> _viewColliders;

		private readonly INow _now;

		private Marker3DBlockRaidModel _raidMarker;

		private bool _canBeRepaired;

		public DefenseBlockRaid3DMarkerUpdater(BattleModel battleModel, DefenseBlockPublicModel defenseBlock, HashSet<Collider> viewColliders, Vector3 position, BattleScreenContent battleScreenContent, DefenseBlockModel defenseBlockModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void CreateOrUpdateMarker(Marker3DBlockRaidModel.RaidMarkerType type)
		{
		}

		private void TryRemoveMarker()
		{
		}
	}
}
