using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class ChangeShowMaskMessage : Message
	{
		private readonly IPrimitiveData<bool> _isEnable;

		public bool IsEnable
		{
			get
			{
				return false;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public ChangeShowMaskMessage(bool isEnable)
		{
		}

		public ChangeShowMaskMessage()
		{
		}
	}
}
