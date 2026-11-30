using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmConfig : IEquatable<RealmConfig>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public Dictionary<string, RealmRegionConfig> RegionConfigs { get; set; }

		public ExpiringResourceDescription RealmsListExpiringResource { get; set; }

		public ExpiringResourceDescription SearchRealmByIdExpiringResource { get; set; }

		public RealmConfig(Dictionary<string, RealmRegionConfig> RegionConfigs, ExpiringResourceDescription RealmsListExpiringResource, ExpiringResourceDescription SearchRealmByIdExpiringResource)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(RealmConfig left, RealmConfig right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(RealmConfig left, RealmConfig right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(RealmConfig other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RealmConfig([System.Runtime.CompilerServices.Nullable(1)] RealmConfig original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out Dictionary<string, RealmRegionConfig> RegionConfigs, out ExpiringResourceDescription RealmsListExpiringResource, out ExpiringResourceDescription SearchRealmByIdExpiringResource)
		{
			RegionConfigs = null;
			RealmsListExpiringResource = null;
			SearchRealmByIdExpiringResource = null;
		}
	}
}
