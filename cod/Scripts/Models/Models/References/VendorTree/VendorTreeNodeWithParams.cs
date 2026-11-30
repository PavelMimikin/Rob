using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.VendorTree
{
	[BinarySerializable]
	public class VendorTreeNodeWithParams
	{
		[CompilerGenerated]
		private readonly Func<VendorTreeNodeDescription> _003CNodeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VendorTreeNodeParams _003CNodeParams_003Ek__BackingField;

		public Func<VendorTreeNodeDescription> NodeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CNodeFunc_003Ek__BackingField;
			}
		}

		public VendorTreeNodeDescription Node
		{
			get
			{
				return null;
			}
		}

		public VendorTreeNodeParams NodeParams
		{
			[CompilerGenerated]
			get
			{
				return _003CNodeParams_003Ek__BackingField;
			}
		}

		public VendorTreeNodeWithParams(Func<VendorTreeNodeDescription> nodeFunc, VendorTreeNodeParams nodeParams)
		{
		}

		public static VendorTreeNodeWithParams New(VendorTreeNodeDescription node, bool isEnabled, InventoryItemsPrice itemsPrice, int coinsPrice, int requiredImprisonmentYears, TierDescription requiredTier, Func<IReadOnlyList<VendorTreeNodeDescription>> requiredNodesFunc)
		{
			return null;
		}
	}
}
