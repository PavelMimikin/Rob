using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages
{
	public class BuyCharacterBagSkinMessage : Message
	{
		private readonly IPrimitiveData<CharacterBagDescription> _skin;

		public CharacterBagDescription Skin
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public BuyCharacterBagSkinMessage(CharacterBagDescription skin)
		{
		}

		public BuyCharacterBagSkinMessage()
		{
		}
	}
}
