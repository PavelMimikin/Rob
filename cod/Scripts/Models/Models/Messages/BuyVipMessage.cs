using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Vip;

namespace Models.Messages
{
	public class BuyVipMessage : Message
	{
		private readonly IPrimitiveData<VipTariffDescription> _tariff;

		public VipTariffDescription Tariff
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

		public BuyVipMessage(VipTariffDescription tariff)
		{
		}

		public BuyVipMessage()
		{
		}
	}
}
