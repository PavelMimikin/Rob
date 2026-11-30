using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ShopPack;

namespace Models.Messages
{
	public class CheatBuyShopPackMessage : Message
	{
		private readonly IPrimitiveData<ShopPackDescription> _pack;

		public ShopPackDescription Pack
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

		public CheatBuyShopPackMessage(ShopPackDescription pack)
		{
		}

		public CheatBuyShopPackMessage()
		{
		}
	}
}
