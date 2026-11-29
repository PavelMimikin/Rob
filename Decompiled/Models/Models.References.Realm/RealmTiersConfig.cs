using System;
using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmTiersConfig
{
	public Func<TierDescription> Tier1Func { get; }

	public TierDescription Tier1 => null;

	public Func<TierDescription> Tier2Func { get; }

	public TierDescription Tier2 => null;

	public Func<TierDescription> Tier3Func { get; }

	public TierDescription Tier3 => null;

	public RealmTiersConfig(Func<TierDescription> tier1Func, Func<TierDescription> tier2Func, Func<TierDescription> tier3Func)
	{
	}
}
