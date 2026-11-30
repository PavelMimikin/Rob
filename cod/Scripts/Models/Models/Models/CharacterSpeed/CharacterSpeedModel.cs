using Models.Models.BattleCharacterStateModel;
using Models.Models.CharacterCargo;
using Models.Models.ItemActionProcess;
using Models.Models.PrimitiveModel;
using Models.Models.ThrowableItem;
using Models.Models.UsableItem;
using Models.Models.WeaponModel;
using Models.References.Character;

namespace Models.Models.CharacterSpeed
{
	public class CharacterSpeedModel
	{
		private readonly BattleCharacterConfig _battleCharacterConfig;

		private readonly IWeaponModel _weaponModel;

		private readonly UsableItemModel _usableItemModel;

		private readonly ThrowableItemModel _throwableItemModel;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private readonly CharacterCargoModel _cargoModel;

		private readonly IBattleCharacterStateModel _stateModel;

		public CharacterSpeedModel(BattleCharacterConfig battleCharacterConfig, IWeaponModel weaponModel, UsableItemModel usableItemModel, CharacterCargoModel cargoModel, IBattleCharacterStateModel stateModel, ThrowableItemModel throwableItemModel, ItemActionProcessModel itemActionProcessModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState)
		{
		}

		public global::Models.References.Character.CharacterSpeed Get()
		{
			return null;
		}
	}
}
