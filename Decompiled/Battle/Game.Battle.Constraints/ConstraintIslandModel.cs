using Utils.Constraints.Components;
using Utils.Constraints.Data;

namespace Game.Battle.Constraints;

public class ConstraintIslandModel
{
	private readonly ConstraintIslandComponent _islandComponent;

	private bool _isAddedToSolver;

	public bool HasConstraintsToSolve { get; }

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
