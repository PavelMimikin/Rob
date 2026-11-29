using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages;

public class BuyCharacterMaskSkinMessage : Message
{
	private readonly IPrimitiveData<CharacterMaskDescription> _skin;

	public CharacterMaskDescription Skin => null;

	public override string Type => null;

	public BuyCharacterMaskSkinMessage(CharacterMaskDescription skin)
	{
	}

	public BuyCharacterMaskSkinMessage()
	{
	}
}
