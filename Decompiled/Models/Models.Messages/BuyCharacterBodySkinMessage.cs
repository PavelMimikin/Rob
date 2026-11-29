using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages;

public class BuyCharacterBodySkinMessage : Message
{
	private readonly IPrimitiveData<CharacterBodyDescription> _skin;

	public CharacterBodyDescription Skin => null;

	public override string Type => null;

	public BuyCharacterBodySkinMessage(CharacterBodyDescription skin)
	{
	}

	public BuyCharacterBodySkinMessage()
	{
	}
}
