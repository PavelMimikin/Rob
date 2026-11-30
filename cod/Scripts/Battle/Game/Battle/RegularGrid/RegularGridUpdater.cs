using System.Collections.Generic;
using Core.Updater;

namespace Game.Battle.RegularGrid
{
	public class RegularGridUpdater : IUpdater
	{
		private readonly RegularGridModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly List<int> _updaterIds;

		private int _cellX;

		private int _cellY;

		public RegularGridUpdater(RegularGridModel model, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}
	}
}
