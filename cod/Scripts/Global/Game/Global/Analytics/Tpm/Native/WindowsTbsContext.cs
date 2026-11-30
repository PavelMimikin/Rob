using System;

namespace Game.Global.Analytics.Tpm.Native
{
	public sealed class WindowsTbsContext : ITbsContext, IDisposable
	{
		private const int ResponseBufferSize = 8192;

		private IntPtr _context;

		public WindowsTbsContext(IntPtr context)
		{
		}

		public NativeResult<byte[]> Submit(byte[] command)
		{
			return default(NativeResult<byte[]>);
		}

		public void Dispose()
		{
		}
	}
}
