using System;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character;

public class BattleCharacterAnimatorLayerDescription : EnumItem
{
	private static readonly Enum<BattleCharacterAnimatorLayerDescription> _enum;

	private readonly Func<BattleCharacterAnimatorLayerDescription> _parentLayerFunc;

	public static ReadOnlyEnum<BattleCharacterAnimatorLayerDescription> Enum => null;

	public static BattleCharacterAnimatorLayerDescription Default => null;

	public static BattleCharacterAnimatorLayerDescription Unarmed { get; }

	public static BattleCharacterAnimatorLayerDescription Rifle { get; }

	public static BattleCharacterAnimatorLayerDescription Pistol { get; }

	public static BattleCharacterAnimatorLayerDescription UsableItem { get; }

	public static BattleCharacterAnimatorLayerDescription Knockout { get; }

	public static BattleCharacterAnimatorLayerDescription CargoBox { get; }

	public static BattleCharacterAnimatorLayerDescription CargoBags { get; }

	public static BattleCharacterAnimatorLayerDescription CargoBushes { get; }

	public static BattleCharacterAnimatorLayerDescription BoxingUnarmed { get; }

	public static BattleCharacterAnimatorLayerDescription ActionUpperBody { get; }

	private BattleCharacterAnimatorLayerDescription(string id, Func<BattleCharacterAnimatorLayerDescription> parentLayerFunc)
		: base(null, 0)
	{
	}

	public BattleCharacterAnimatorLayerDescription GetParentLayer()
	{
		return null;
	}
}
