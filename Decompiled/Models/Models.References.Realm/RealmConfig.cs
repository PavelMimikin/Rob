using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public record RealmConfig(Dictionary<string, RealmRegionConfig> RegionConfigs, ExpiringResourceDescription RealmsListExpiringResource, ExpiringResourceDescription SearchRealmByIdExpiringResource)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public Dictionary<string, RealmRegionConfig> RegionConfigs { get; set; }

	public ExpiringResourceDescription RealmsListExpiringResource { get; set; }

	public ExpiringResourceDescription SearchRealmByIdExpiringResource { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(RealmConfig? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RealmConfig(RealmConfig original)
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
