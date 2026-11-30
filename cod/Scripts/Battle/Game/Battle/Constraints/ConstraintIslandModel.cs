using System.Runtime.CompilerServices;
using Utils.Constraints.Components;
using Utils.Constraints.Data;

namespace Game.Battle.Constraints
{
	public class ConstraintIslandModel
	{
		private readonly ConstraintIslandComponent _islandComponent;

		private bool _isAddedToSolver;

		[CompilerGenerated]
		private readonly bool _003CHasConstraintsToSolve_003Ek__BackingField;

		public bool HasConstraintsToSolve
		{
			[CompilerGenerated]
			get
			{
				return _003CHasConstraintsToSolve_003Ek__BackingField;
			}
		}

		public ConstraintIslandModel(ConstraintIslandComponent islandComponent)
		{
		}

		public void AddConstraintsToSolver(ConstraintSolverData constraintSolverData)
		{
		}

		public void RemoveConstraintsFromSolver(ConstraintSolverData constraintSolverData)
		{
		}

		public void SetEnabled(ConstraintSolverData constraintSolverData, bool value)
		{
		}
	}
}
