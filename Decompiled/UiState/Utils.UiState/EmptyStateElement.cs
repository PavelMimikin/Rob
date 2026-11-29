namespace Utils.UiState;

public class EmptyStateElement : StateElementBase
{
	private static EmptyStateElement _element;

	public static EmptyStateElement Element => null;

	public override string StateName => null;

	public override int MaxState => 0;

	public override void SetState(string stateName)
	{
	}

	public override bool IsStatesExists()
	{
		return false;
	}

	public override void ApplyStateToTarget(int index)
	{
	}

	public override void ApplyStateToTarget(string stateName)
	{
	}

	public override void TakeTargetToState(int index)
	{
	}

	public override void TakeTargetToState(string stateName)
	{
	}
}
