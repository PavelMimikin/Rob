using Models.References.Inventory;
using UnityEngine.Localization;

namespace Game.Global.UI;

public class SimpleTooltipContext : ITooltipContext
{
	public LocalizedString Name { get; }

	public RarityItem Rarity { get; }

	public LocalizedString Description { get; }

	public SimpleTooltipContext(LocalizedString name, RarityItem rarity, LocalizedString description)
	{
	}
}
