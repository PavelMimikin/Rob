using System;

namespace Epic.OnlineServices
{
	public sealed class EpicAccountId : Handle
	{
		public EpicAccountId()
		{
		}

		public EpicAccountId(IntPtr innerHandle)
		{
		}

		public static EpicAccountId FromString(Utf8String accountIdString)
		{
			return null;
		}

		public static explicit operator EpicAccountId(Utf8String accountIdString)
		{
			return null;
		}

		public bool IsValid()
		{
			return false;
		}

		public Result ToString(out Utf8String outBuffer)
		{
			outBuffer = null;
			return Result.Success;
		}

		public override string ToString()
		{
			return null;
		}

		public override string ToString(string format, IFormatProvider formatProvider)
		{
			return null;
		}

		public static explicit operator Utf8String(EpicAccountId accountId)
		{
			return null;
		}
	}
}
