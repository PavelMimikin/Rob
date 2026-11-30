using Core.Updater;
using Models.Models.BattleCharacter;
using Models.Models.RegularGrids;
using Models.Models.TransformModel;
using Models.References.Location;
using Models.References.Replication;
using Models.RegularGrid;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugReplicationGridUpdater : IUpdater
	{
		private const float _detailedGridDuration = 2f;

		private const float _duration = 0.03f;

		private const float _height = 10f;

		private readonly bool _drawDetailedGrid;

		private readonly ITransformModel _transform;

		private readonly DebugReplicationGridView _view;

		private readonly IRegularGrids _grids;

		private readonly LocationReplicationGridDescription _locationReplicationGridDescription;

		private float _ts;

		public DebugReplicationGridUpdater(BattleCharacterModel model, LocationDescription location, IReplicationGridLayers replicationGridLayers, GameObject parent, bool drawDetailedGrid = false)
		{
		}

		public void Update()
		{
		}

		private bool TryGetSelectedGrid(out ReplicationGridLayer layer)
		{
			layer = default(ReplicationGridLayer);
			return false;
		}

		private void DrawGrid(ReplicationGridLayer replicationGridLayer)
		{
		}

		private void DrawAllGridCells(IRegularGrid grid)
		{
		}

		private void DrawGridCellsInRadius(IRegularGrid grid, int xIndex, int yIndex, int radius, Color color)
		{
		}
	}
}
