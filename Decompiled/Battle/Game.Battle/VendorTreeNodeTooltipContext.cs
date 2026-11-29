using Game.Global.UI;
using Models.References.VendorTree;

namespace Game.Battle;

public class VendorTreeNodeTooltipContext : ITooltipContext
{
	public VendorTreeNodeDescription Description { get; }

	public VendorTreeNodeTooltipContext(VendorTreeNodeDescription description)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
