using System;
using System.Collections.Generic;
using System.Numerics;
using Core.Updater;
using Models.RegularGrid;

namespace Game.Battle.RegularGrid
{
	public class RegularGridModel
	{
		private readonly float _radius;

		private readonly Dictionary<int, IUpdater> _updaters;

		private readonly Models.RegularGrid.RegularGrid _grid;

		private int _counter;

		public RegularGridModel(Vector3 geometricSize, int cellSize, Vector3 center, float radius)
		{
		}

		public void Add(IUpdater updater, float x, float y)
		{
		}

		public void Update(List<int> updaters)
		{
		}

		public void Find(float x, float y, List<int> searchResult)
		{
		}

		public ValueTuple<int, int> GetCellIndexes(float x, float y)
		{
			return default(ValueTuple<int, int>);
		}
	}
}
