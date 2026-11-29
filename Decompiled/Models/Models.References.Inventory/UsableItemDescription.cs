using System;
using Models.References.Character;
using Models.References.TimeEffect;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public class UsableItemDescription : MyEnumItem
{
	public Func<UsableItemTypeDescription> TypeFunc { get; }

	public UsableItemTypeDescription Type => null;

	public long TakeInTime { get; }

	public long CastTime { get; }

	public long PostCastTime { get; }

	public bool CanUseInMove { get; }

	public bool CanUseAutoRepeat { get; }

	public bool AllowToChangeCrouchState { get; }

	public bool IsInterruptByJumpInput { get; }

	public CharacterSpeed CharacterSpeed { get; }

	public Func<BattleCharacterAnimatorLayerDescription> CharacterAnimatorLayerFunc { get; }

	public BattleCharacterAnimatorLayerDescription CharacterAnimatorLayer => null;

	public Func<BattleCharacterAnimatorStateDescription> CastSpecialCharacterAnimatorStateFunc { get; }

	public BattleCharacterAnimatorStateDescription CastSpecialCharacterAnimatorState => null;

	public Func<BattleCharacterAnimatorStateDescription> PostCastSpecialCharacterAnimatorStateFunc { get; }

	public BattleCharacterAnimatorStateDescription PostCastSpecialCharacterAnimatorState => null;

	public Func<HealItemDescription> HealItemFunc { get; }

	public HealItemDescription HealItem => null;

	public Func<TimeEffectDescription> TimeEffectFunc { get; }

	public TimeEffectDescription TimeEffect => null;

	public Func<RestoreArmorDescription> RestoreArmorFunc { get; }

	public RestoreArmorDescription RestoreArmor => null;

	public bool IsRestoreArmor => false;

	public bool IsHealItem => false;

	public bool IsTimeEffectItem => false;

	public bool IsNotFullHealthRequired { get; }

	public UsableItemDescription(string id, int index, Func<UsableItemTypeDescription> typeFunc, long takeInTime, long castTime, long postCastTime, bool canUseInMove, bool canUseAutoRepeat, bool isNotFullHealthRequired, bool allowToChangeCrouchState, bool isInterruptByJumpInput, CharacterSpeed characterSpeed, Func<BattleCharacterAnimatorLayerDescription> characterAnimatorLayerFunc, Func<BattleCharacterAnimatorStateDescription> castSpecialCharacterAnimatorStateFunc, Func<BattleCharacterAnimatorStateDescription> postCastSpecialCharacterAnimatorStateFunc, Func<HealItemDescription> healItemFunc = null, Func<TimeEffectDescription> timeEffectFunc = null, Func<RestoreArmorDescription> restoreArmorFunc = null)
		: base(null, 0)
	{
	}
}
