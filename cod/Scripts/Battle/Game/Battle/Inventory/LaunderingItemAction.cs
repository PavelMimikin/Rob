using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	public class LaunderingItemAction : IItemAction
	{
		[CompilerGenerated]
		private readonly IItemMoveContext _003CFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CToEntityId_003Ek__BackingField;

		public IItemMoveContext From
		{
			[CompilerGenerated]
			get
			{
				return _003CFrom_003Ek__BackingField;
			}
		}

		public int ToEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CToEntityId_003Ek__BackingField;
			}
		}

		public LaunderingItemAction(IItemMoveContext from, int toEntityId)
		{
		}
	}
}
