using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages
{
	public class BuyCharacterKeychainSkinMessage : Message
	{
		private readonly IPrimitiveData<CharacterKeychainDescription> _skin;

		public CharacterKeychainDescription Skin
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

		public BuyCharacterKeychainSkinMessage(CharacterKeychainDescription skin)
		{
		}

		public BuyCharacterKeychainSkinMessage()
		{
		}
	}
}
