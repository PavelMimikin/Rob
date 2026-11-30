using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.ShopPack
{
	[BinarySerializable]
	public class ShopPackDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<ShopPackItemDescription> _003CContents_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAvailabilityStartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CAvailabilityEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPermanent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		public IReadOnlyList<ShopPackItemDescription> Contents
		{
			[CompilerGenerated]
			get
			{
				return _003CContents_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public long AvailabilityStartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailabilityStartTs_003Ek__BackingField;
			}
		}

		public long AvailabilityEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailabilityEndTs_003Ek__BackingField;
			}
		}

		public bool IsPermanent
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPermanent_003Ek__BackingField;
			}
		}

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool HasPrice
		{
			get
			{
				return false;
			}
		}

		public bool HasIndividualTimer
		{
			get
			{
				return false;
			}
		}

		public ShopPackDescription(string id, int index, IReadOnlyList<ShopPackItemDescription> contents, int cryptoCoinsPrice, long availabilityStartTs, long availabilityEndTs, bool isPermanent, bool isHidden)
			: base(null, 0)
		{
		}

		public bool IsAvailableByTimer(long now)
		{
			return false;
		}
	}
}
