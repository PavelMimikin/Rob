using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm.Native
{
	[IsReadOnly]
	public struct NativeResult<T>
	{
		[CompilerGenerated]
		private readonly T _003CValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NativeError _003CError_003Ek__BackingField;

		public T Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public NativeError Error
		{
			[CompilerGenerated]
			get
			{
				return _003CError_003Ek__BackingField;
			}
		}

		public bool IsSuccess
		{
			get
			{
				return false;
			}
		}

		private NativeResult(T value, NativeError error)
		{
			_003CValue_003Ek__BackingField = default(T);
			_003CError_003Ek__BackingField = null;
		}

		public static NativeResult<T> Success(T value)
		{
			return default(NativeResult<T>);
		}

		public static NativeResult<T> Fail(NativeError error)
		{
			return default(NativeResult<T>);
		}

		public static NativeResult<T> Fail(string domain, uint code)
		{
			return default(NativeResult<T>);
		}
	}
}
