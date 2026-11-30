using System;
using Core.Updater;
using Game.Battle.Constraints;
using Utils.Constraints.Data;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehicleConstraintIslandEnableUpdater : LODUpdater, IUpdater
	{
		private readonly ConstraintSolverData _constraintSolverData;

		private readonly ConstraintIslandModel _constraintIslandModel;

		private readonly Func<bool> _isSleepingFunc;

		private const int _ticksCountBeforeDisable = 1;

		private int _disableCounter;

		public VehicleConstraintIslandEnableUpdater(ConstraintSolverData constraintSolverData, ConstraintIslandModel constraintIslandModel, Func<bool> isSleepingFunc)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
