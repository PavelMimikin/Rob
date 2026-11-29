using Framework.Replication.Data.List;
using Game.Global.PlayerPrefsFile;

namespace Game.Global.Inventory.Reveal.Models;

public class InventoryRevealModels
{
	public static IRevealContainerModel Dummy { get; }

	public InventoryRevealModel Permanent { get; }

	public InventoryRevealModel Temporary { get; }

	public bool IsLoaded { get; private set; }

	public void Save(ListData<RevealContainerPrefsData> listData)
	{
	}

	public void TryLoad(ListData<RevealContainerPrefsData> listData)
	{
	}
}
