using System.Collections.Generic;
using Game.Global.SkinCenter.Context;

namespace Game.Global.UI.SkinCenter;

public class SkinCenterContextsModel
{
	public List<SkinCenterItemsGroupModel> ItemGroups { get; }

	public List<ISkinCenterItemContext> Items { get; }

	public List<ISkinCenterColorContext> PrimaryColor { get; }

	public List<ISkinCenterColorContext> SecondaryColor { get; }

	public List<ISkinCenterColorContext> TertiaryColor { get; }

	public void Clear()
	{
	}
}
