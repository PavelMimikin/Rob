using Framework.Replication.Data;
using Framework.Replication.Data.Set;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Game.Global.PlayerPrefsFile;

public class UnlockedSkinsData : CompositeData
{
	public SetData<CarDescription> CarsUnlocked { get; }

	public SetData<HelicopterDescription> HelicoptersUnlocked { get; }

	public SetData<WeaponSkinDescription> WeaponSkinsUnlocked { get; }

	public SetData<EmotionDescription> EmotionsUnlocked { get; }

	public SetData<CharacterBodyDescription> BodySkinsUnlocked { get; }

	public SetData<CharacterFBodyDescription> FBodySkinsUnlocked { get; }

	public SetData<CharacterBagDescription> BagSkinsUnlocked { get; }

	public SetData<CharacterMaskDescription> MaskSkinsUnlocked { get; }

	public SetData<CharacterKeychainDescription> KeychainsUnlocked { get; }
}
