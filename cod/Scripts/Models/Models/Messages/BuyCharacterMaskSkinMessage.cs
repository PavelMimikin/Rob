using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;

namespace Models.Messages
{
	public class BuyCharacterMaskSkinMessage : Message
	{
		private readonly IPrimitiveData<CharacterMaskDescription> _skin;

		public CharacterMaskDescription Skin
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

		public BuyCharacterMaskSkinMessage(CharacterMaskDescription skin)
		{
		}

		public BuyCharacterMaskSkinMessage()
		{
		}
	}
}
