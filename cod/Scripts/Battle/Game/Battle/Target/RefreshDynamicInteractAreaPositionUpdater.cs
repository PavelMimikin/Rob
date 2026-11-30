using System;
using System.Collections.Generic;
using Core.Updater;
using Models.Models.PositionModel;
using Models.RegularGrid;

namespace Game.Battle.Target
{
	public class RefreshDynamicInteractAreaPositionUpdater : IDisposableUpdater, IUpdater, IDisposable
	{
		private readonly Models.RegularGrid.RegularGrid _regularGrid;

		private readonly Dictionary<int, InteractAreasTargetObject> _obbsByGridId;

		private readonly HashSet<InteractAreasTargetObject> _areasNearToPlayer;

		private readonly IPositionModel _positionModel;

		private readonly int _gridId;

		private float _x;

		private float _z;

		public RefreshDynamicInteractAreaPositionUpdater(InteractAreasNearPlayerModel nearModel, InteractAreasTargetObject targetObject)
		{
		}

		public void Update()
		{
		}

		public void Dispose()
		{
		}
	}
}
