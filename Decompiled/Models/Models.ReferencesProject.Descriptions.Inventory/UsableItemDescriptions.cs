using Framework.Replication.Enum;
using Models.References.Character;
using Models.References.Inventory;
using Models.References.TimeEffect;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class UsableItemDescriptions
{
	private static readonly Enum<UsableItemDescription> _enum;

	public static ReadOnlyEnum<UsableItemDescription> Enum => null;

	public static UsableItemDescription SyringeUncommon { get; }

	public static UsableItemDescription SyringeEpic { get; }

	public static UsableItemDescription ArmorPlateUncommon { get; }

	public static UsableItemDescription ArmorPlateEpic { get; }

	public static UsableItemDescription PainkillerUncommon { get; }

	public static UsableItemDescription PainkillerEpic { get; }

	public static UsableItemDescription AfakUncommon { get; }

	private static UsableItemDescription New(string id, UsableItemTypeDescription type, long takeInTime, long castTime, long postCastTime, bool canUseInMove, bool canUseAutoRepeat, bool isNotFullHealthRequired, bool allowToChangeCrouchState, bool isInterruptByJumpInput, CharacterSpeed characterSpeed, BattleCharacterAnimatorLayerDescription characterAnimatorLayer, BattleCharacterAnimatorStateDescription castSpecialCharacterAnimatorState, BattleCharacterAnimatorStateDescription postCastSpecialCharacterAnimatorState, HealItemDescription healItem = null, TimeEffectDescription timeEffect = null, RestoreArmorDescription restoreArmor = null)
	{
		return null;
	}
}
