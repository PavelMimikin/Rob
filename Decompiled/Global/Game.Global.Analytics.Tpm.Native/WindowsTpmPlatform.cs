using System;

namespace Game.Global.Analytics.Tpm.Native;

public sealed class WindowsTpmPlatform : ITpmPlatform
{
	private const int OsVersionMajorOffset = 4;

	private const int OsVersionMinorOffset = 8;

	private const int OsVersionBuildOffset = 12;

	public bool IsSupported => false;

	public string GetWindowsVersion()
	{
		return null;
	}

	public NativeResult<uint> GetTpmVersion()
	{
		return default;
	}

	public NativeResult<IPcpProvider> OpenPcpProvider()
	{
		return default;
	}

	public NativeResult<ITbsContext> OpenTbsContext()
	{
		return default;
	}

	private static void ClearBuffer(IntPtr buffer, int size)
	{
	}
}
