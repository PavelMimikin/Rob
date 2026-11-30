using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	[IsReadOnly]
	public struct UnsetItemAction : IItemAction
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

		public UnsetItemAction(IItemMoveContext from)
		{
			_003CFrom_003Ek__BackingField = null;
		}
	}
}
