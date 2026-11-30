using System;

namespace Game.Global.Analytics.Tpm.Native
{
	public interface ITbsContext : IDisposable
	{
		NativeResult<byte[]> Submit(byte[] command);
	}
}
