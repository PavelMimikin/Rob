using System.Collections.Generic;
using Core.Updater;
using Models.RegularGrid;
using Utils.Constraints.Components;
using Utils.Constraints.Data;

namespace Game.Battle.Constraints
{
	public class LocationConstraintIslandsUpdater : IUpdater
	{
		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly ConstraintSolverData _constraintSolverData;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly float _radius;

		private readonly Dictionary<int, ConstraintIslandComponent> _constraintIslands;

		private readonly List<int> _regularGridQueryResult;

		private HashSet<int> _oldEnabledConstraintIslands;

		private HashSet<int> _newEnabledConstraintIslands;

		private int _playerCellX;

		private int _playerCellZ;

		public LocationConstraintIslandsUpdater(Models.RegularGrid.RegularGrid regularGrid, ConstraintSolverData constraintSolverData, IBattleEntitiesModel battleEntitiesModel, List<ConstraintIslandComponent> locationConstraintIslands, float radius)
		{
		}

		public void Update()
		{
		}

		private void EnableConstraintIsland(int constraintIslandId)
		{
		}

		private void DisableConstraintIsland(int constraintIslandId)
		{
		}
	}
}
