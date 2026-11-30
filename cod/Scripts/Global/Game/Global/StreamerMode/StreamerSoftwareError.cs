using System.Runtime.CompilerServices;

namespace Game.Global.StreamerMode
{
	[IsReadOnly]
	public struct StreamerSoftwareError
	{
		public enum ErrorType
		{
			Fatal = 0,
			Rejected = 1
		}

		[CompilerGenerated]
		private readonly ErrorType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CMessage_003Ek__BackingField;

		public ErrorType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public string Message
		{
			[CompilerGenerated]
			get
			{
				return _003CMessage_003Ek__BackingField;
			}
		}

		public StreamerSoftwareError(ErrorType type, string message)
		{
			_003CType_003Ek__BackingField = ErrorType.Fatal;
			_003CMessage_003Ek__BackingField = null;
		}
	}
}
