using Framework.Replication.Data;
using Framework.Replication.Data.Set;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Game.Global.PlayerPrefsFile;

public class ReputationPrefsData : CompositeData
{
	public SetData<int> Tattoo { get; }

	public SetData<CharacterBodyDescription> BodySkin { get; }

	public SetData<CharacterFBodyDescription> FBodySkin { get; }

	public SetData<CharacterBagDescription> BagSkin { get; }

	public SetData<CharacterMaskDescription> MaskSkin { get; }

	public SetData<CharacterKeychainDescription> KeychainSkin { get; }

	public SetData<WeaponSkinDescription> WeaponSkin { get; }

	public SetData<EmotionDescription> Emotion { get; }

	public SetData<CarDescription> Car { get; }

	public SetData<HelicopterDescription> Helicopter { get; }
}
