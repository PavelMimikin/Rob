using System;
using System.Collections.Generic;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class SuicideConfig
{
	public Lazy<IReadOnlyList<UserTargetBattleDescription>> LazyTargetBattles { get; }

	public IReadOnlyList<UserTargetBattleDescription> TargetBattles => null;

	public SuicideConfig(Lazy<IReadOnlyList<UserTargetBattleDescription>> lazyTargetBattles)
	{
	}
}
