using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Realm;
using References.Attributes;

namespace Models.References.VendorTree
{
	[BinarySerializable]
	public class VendorTreeNodeParams
	{
		[CompilerGenerated]
		private readonly bool _003CIsEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemsPrice _003CItemsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRequiredImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TierDescription> _003CRequiredTierFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<VendorTreeNodeDescription>> _003CRequiredNodesLazy_003Ek__BackingField;

		public bool IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEnabled_003Ek__BackingField;
			}
		}

		public InventoryItemsPrice ItemsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CItemsPrice_003Ek__BackingField;
			}
		}

		public int CoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCoinsPrice_003Ek__BackingField;
			}
		}

		public int RequiredImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredImprisonmentYears_003Ek__BackingField;
			}
		}

		public Func<TierDescription> RequiredTierFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredTierFunc_003Ek__BackingField;
			}
		}

		public TierDescription RequiredTier
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<VendorTreeNodeDescription>> RequiredNodesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredNodesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<VendorTreeNodeDescription> RequiredNodes
		{
			get
			{
				return null;
			}
		}

		public VendorTreeNodeParams(bool isEnabled, InventoryItemsPrice itemsPrice, int coinsPrice, int requiredImprisonmentYears, Func<TierDescription> requiredTierFunc, Lazy<IReadOnlyList<VendorTreeNodeDescription>> requiredNodesLazy)
		{
		}
	}
}
