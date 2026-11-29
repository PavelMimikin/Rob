using Game.Battle.Inputs;

namespace Game.Battle.Buyer;

public class BuyerDialogModel
{
	private int _lastInventoryChangedUpdate;

	public InputModel TotalWorkbenchInfoInputModel { get; }

	public bool WasInventoryChangedThisFrame => false;

	public void MarkInventoryChanged()
	{
	}
}
