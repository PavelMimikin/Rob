using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages;

public class BuyCharacterFBodySkinMessage : Message
{
	private readonly IPrimitiveData<CharacterFBodyDescription> _skin;

	public CharacterFBodyDescription Skin => null;

	public override string Type => null;

	public BuyCharacterFBodySkinMessage(CharacterFBodyDescription skin)
	{
	}

	public BuyCharacterFBodySkinMessage()
	{
	}
}
