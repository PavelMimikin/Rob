using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages;

public class BuyCharacterBagSkinMessage : Message
{
	private readonly IPrimitiveData<CharacterBagDescription> _skin;

	public CharacterBagDescription Skin => null;

	public override string Type => null;

	public BuyCharacterBagSkinMessage(CharacterBagDescription skin)
	{
	}

	public BuyCharacterBagSkinMessage()
	{
	}
}
