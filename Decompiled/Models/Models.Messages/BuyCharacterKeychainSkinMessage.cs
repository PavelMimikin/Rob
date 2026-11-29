using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages;

public class BuyCharacterKeychainSkinMessage : Message
{
	private readonly IPrimitiveData<CharacterKeychainDescription> _skin;

	public CharacterKeychainDescription Skin => null;

	public override string Type => null;

	public BuyCharacterKeychainSkinMessage(CharacterKeychainDescription skin)
	{
	}

	public BuyCharacterKeychainSkinMessage()
	{
	}
}
