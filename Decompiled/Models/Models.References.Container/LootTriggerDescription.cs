using System;
using Framework.Core.Identified;
using Models.References.RobberAuthority;
using References.Attributes;

namespace Models.References.Container;

[BinarySerializable]
public class LootTriggerDescription : Identified
{
	public bool CheckSolo { get; }

	public Func<RobberAuthorityLevelDescription> AuthorityLevelFunc { get; }

	public RobberAuthorityLevelDescription AuthorityLevel => null;

	public LootTriggerDescription(string id, bool checkSolo, Func<RobberAuthorityLevelDescription> authorityLevelFunc)
		: base(null)
	{
	}
}
