using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.ShopPack;

namespace Models.Messages
{
	public class BuyShopPackMessage : Message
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

		public BuyShopPackMessage(ShopPackDescription pack)
		{
		}

		public BuyShopPackMessage()
		{
		}
	}
}
