using System;

namespace Epic.OnlineServices.PlayerDataStorage;

internal static class OnWriteFileDataCallbackInternalImplementation
{
	private static OnWriteFileDataCallbackInternal s_Delegate;

	public static OnWriteFileDataCallbackInternal Delegate => null;

	[MonoPInvokeCallback(typeof(OnWriteFileDataCallbackInternal))]
	public static WriteResult EntryPoint(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten)
	{
		outDataWritten = default;
		return (WriteResult)0;
	}
}
