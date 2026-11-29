using Game.Global.UI;
using Models.References.VendorTree;

namespace Game.Battle;

public class VendorTreeImprisonmentLockedNodeTooltipContext : ITooltipContext
{
	public VendorTreeNodeDescription Description { get; }

	public VendorTreeImprisonmentLockedNodeTooltipContext(VendorTreeNodeDescription description)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
