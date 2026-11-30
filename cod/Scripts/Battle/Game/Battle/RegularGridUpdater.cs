using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Models.RegularGrid;

namespace Game.Battle
{
	public class RegularGridUpdater : IUpdater
	{
		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly float _radius;

		private readonly Action<int> _startElement;

		private readonly Action<int> _stopElement;

		private readonly bool _shouldStopDeleted;

		private readonly HashSet<int> _currentIds;

		private readonly HashSet<int> _resultHashSetIds;

		private readonly List<int> _resultListIds;

		private readonly List<int> _removeIds;

		private int _cellX;

		private int _cellY;

		public RegularGridUpdater(Models.RegularGrid.RegularGrid regularGrid, IBattleEntitiesModel battleEntitiesModel, float radius, Action<int> startElement, Action<int> stopElement, bool shouldStopDeleted, IRegisterDisposable registerDisposable)
		{
		}

		public virtual void Update()
		{
		}

		private void UpdateRegularGrid()
		{
		}

		private void ClearDeletedIds()
		{
		}

		private void Dispose()
		{
		}
	}
}
