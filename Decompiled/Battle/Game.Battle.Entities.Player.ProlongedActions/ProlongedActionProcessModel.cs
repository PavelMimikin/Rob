namespace Game.Battle.Entities.Player.ProlongedActions;

public class ProlongedActionProcessModel
{
	public IProlongedAction Action { get; set; }

	public bool IsActive => false;

	public bool TryGetInterruptAction(out IInterruptAction action)
	{
		action = null;
		return false;
	}
}
