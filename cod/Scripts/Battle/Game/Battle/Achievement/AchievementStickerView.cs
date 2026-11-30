using Core;
using Game.Battle.Achievement.StickerFx;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using UI;
using UnityEngine;

namespace Game.Battle.Achievement
{
	public class AchievementStickerView : MonoBehaviour
	{
		[field: SerializeField]
		public IdentifiedProperty<CharacterBodyDescription> Body { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CharacterFBodyDescription> FBody { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CharacterBagDescription> Bag { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CharacterMaskDescription> Mask { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CharacterKeychainDescription> Keychain { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<WeaponSkinDescription> WeaponSkin { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<EmotionDescription> Emotion { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<CarDescription> Car { get; private set; }

		[field: SerializeField]
		public IdentifiedProperty<HelicopterDescription> Helicopter { get; private set; }

		[field: SerializeField]
		public Text Condition { get; private set; }

		[field: SerializeField]
		public StickerFxView Fx { get; private set; }

		[field: SerializeField]
		public PointerButtonView Button { get; private set; }
	}
}
