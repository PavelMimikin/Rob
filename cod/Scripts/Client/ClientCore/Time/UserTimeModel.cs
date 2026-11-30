using System.Runtime.CompilerServices;
using Framework.Core.Now;

namespace ClientCore.Time
{
	public class UserTimeModel
	{
		private const float _valueInTimeChangeSpeed = 0.5f;

		[CompilerGenerated]
		private readonly ISetNow _003CServerNow_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientServerShiftModel _003CShiftModel_003Ek__BackingField;

		public ISetNow ServerNow
		{
			[CompilerGenerated]
			get
			{
				return _003CServerNow_003Ek__BackingField;
			}
		}

		public ClientServerShiftModel ShiftModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShiftModel_003Ek__BackingField;
			}
		}

		public UserTimeModel(INow now)
		{
		}
	}
}
