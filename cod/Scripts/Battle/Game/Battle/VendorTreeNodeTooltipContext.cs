using System.Runtime.CompilerServices;
using Game.Global.UI;
using Models.References.VendorTree;

namespace Game.Battle
{
	public class VendorTreeNodeTooltipContext : ITooltipContext
	{
		[CompilerGenerated]
		private readonly VendorTreeNodeDescription _003CDescription_003Ek__BackingField;

		public VendorTreeNodeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public VendorTreeNodeTooltipContext(VendorTreeNodeDescription description)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
