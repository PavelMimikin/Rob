using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	[IsReadOnly]
	public struct BuyItemAction : IItemAction
	{
		[CompilerGenerated]
		private readonly TraderItemMoveContext _003CFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IItemMoveContext _003CTo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTotalPrice_003Ek__BackingField;

		public TraderItemMoveContext From
		{
			[CompilerGenerated]
			get
			{
				return _003CFrom_003Ek__BackingField;
			}
		}

		public IItemMoveContext To
		{
			[CompilerGenerated]
			get
			{
				return _003CTo_003Ek__BackingField;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public int TotalPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CTotalPrice_003Ek__BackingField;
			}
		}

		public BuyItemAction(TraderItemMoveContext from, IItemMoveContext to, int count, int totalPrice)
		{
			_003CFrom_003Ek__BackingField = null;
			_003CTo_003Ek__BackingField = null;
			_003CCount_003Ek__BackingField = 0;
			_003CTotalPrice_003Ek__BackingField = 0;
		}
	}
}
