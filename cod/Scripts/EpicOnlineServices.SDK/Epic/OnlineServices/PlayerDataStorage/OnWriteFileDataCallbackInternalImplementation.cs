using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	internal static class OnWriteFileDataCallbackInternalImplementation
	{
		private static OnWriteFileDataCallbackInternal s_Delegate;

		public static OnWriteFileDataCallbackInternal Delegate
		{
			get
			{
				return null;
			}
		}

		[MonoPInvokeCallback(typeof(OnWriteFileDataCallbackInternal))]
		public static WriteResult EntryPoint(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten)
		{
			outDataWritten = default(uint);
			return (WriteResult)0;
		}
	}
}
