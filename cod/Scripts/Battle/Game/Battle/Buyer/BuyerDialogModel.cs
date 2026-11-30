using System.Runtime.CompilerServices;
using Game.Battle.Inputs;

namespace Game.Battle.Buyer
{
	public class BuyerDialogModel
	{
		[CompilerGenerated]
		private readonly InputModel _003CTotalWorkbenchInfoInputModel_003Ek__BackingField;

		private int _lastInventoryChangedUpdate;

		public InputModel TotalWorkbenchInfoInputModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalWorkbenchInfoInputModel_003Ek__BackingField;
			}
		}

		public bool WasInventoryChangedThisFrame
		{
			get
			{
				return false;
			}
		}

		public void MarkInventoryChanged()
		{
		}
	}
}
