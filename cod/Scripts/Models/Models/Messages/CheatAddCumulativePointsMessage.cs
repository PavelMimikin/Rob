using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatAddCumulativePointsMessage : Message
	{
		private readonly IPrimitiveData<int> _cumulativePoints;

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatAddCumulativePointsMessage(int cumPoints)
		{
		}

		public CheatAddCumulativePointsMessage()
		{
		}
	}
}
