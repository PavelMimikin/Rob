using System.Runtime.CompilerServices;

namespace Game.Battle.Inventory
{
	[IsReadOnly]
	public struct MoveItemAction : IItemAction
	{
		[CompilerGenerated]
		private readonly IItemMoveContext _003CFrom_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IItemMoveContext _003CTo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		public IItemMoveContext From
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

		public MoveItemAction(IItemMoveContext from, IItemMoveContext to, int count)
		{
			_003CFrom_003Ek__BackingField = null;
			_003CTo_003Ek__BackingField = null;
			_003CCount_003Ek__BackingField = 0;
		}
	}
}
