using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	public class ItemUseAction : IUseItemAction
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

		public ItemUseAction(IItemMoveContext from)
		{
		}
	}
}
