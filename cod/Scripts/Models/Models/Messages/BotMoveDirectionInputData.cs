using System.Numerics;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class BotMoveDirectionInputData : CompositeData, IPrimitiveData<BotMoveDirectionInput>, IData
	{
		private readonly IPrimitiveData<Vector2> _input;

		private readonly IPrimitiveData<long> _time;

		public BotMoveDirectionInput Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
