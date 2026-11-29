using System.Collections.Generic;
using UI.Paginator;

namespace Game.Battle.Inventory.Pages;

public abstract class InventoryPaginatorModel : IPaginatorModel
{
	public int PageIndex { get; private set; }

	public int TotalPages { get; }

	public List<int> FilledPages { get; }

	public abstract bool IsEmpty { get; }

	protected InventoryPaginatorModel(int pagesCount)
	{
	}

	public void Next()
	{
	}

	public void Previous()
	{
	}

	public void GoTo(int pageIndex)
	{
	}

	public bool HasItemsOnPage(int pageIndex)
	{
		return false;
	}
}
