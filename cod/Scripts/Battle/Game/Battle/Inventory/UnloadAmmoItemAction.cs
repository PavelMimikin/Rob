using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	[IsReadOnly]
	public struct UnloadAmmoItemAction : IItemAction
	{
		[CompilerGenerated]
		private readonly IItemMoveContext _003CFrom_003Ek__BackingField;

		public IItemMoveContext From
		{
			[CompilerGenerated]
			get
			{
				return _003CFrom_003Ek__BackingField;
			}
		}

		public UnloadAmmoItemAction(IItemMoveContext from)
		{
			_003CFrom_003Ek__BackingField = null;
		}
	}
}
