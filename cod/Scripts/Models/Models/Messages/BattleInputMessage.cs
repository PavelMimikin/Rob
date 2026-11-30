using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Prediction;

namespace Models.Messages
{
	public class BattleInputMessage : Message
	{
		private readonly IPrimitiveData<long> _worldStateIndex;

		private readonly BattleInputMessageData _previousInput;

		private readonly BattleInputMessageData _currentInput;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public long WorldStateIndex
		{
			get
			{
				return 0L;
			}
		}

		public BattleInputData PreviousInput
		{
			get
			{
				return default(BattleInputData);
			}
		}

		public BattleInputData CurrentInput
		{
			get
			{
				return default(BattleInputData);
			}
		}

		public void Set(long worldStateIndex, [In][IsReadOnly] ref BattleInputData previousInput, [In][IsReadOnly] ref BattleInputData currentInput)
		{
		}
	}
}
