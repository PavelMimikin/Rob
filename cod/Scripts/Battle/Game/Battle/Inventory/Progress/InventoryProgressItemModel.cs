namespace Game.Battle.Inventory.Progress
{
	public class InventoryProgressItemModel
	{
		public bool IsUsing
		{
			get
			{
				return false;
			}
		}

		public float Progress { get; private set; }

		public long ReloadEndTs { get; set; }

		public IItemMoveContext SourceItemContext { get; set; }

		public IItemMoveContext TargetItemContext { get; set; }

		public void SetProgress(float progress)
		{
		}

		public void SetSource(IItemMoveContext itemMoveContext)
		{
		}

		public void SetTarget(IItemMoveContext target)
		{
		}

		public void Clear()
		{
		}

		public bool IsEqualsSource(IItemMoveContext context)
		{
			return false;
		}
	}
}
