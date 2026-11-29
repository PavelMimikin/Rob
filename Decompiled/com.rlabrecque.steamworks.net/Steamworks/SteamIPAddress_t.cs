using System;
using System.Net;
using System.Runtime.InteropServices;

namespace Steamworks;

[Serializable]
[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 20)]
public struct SteamIPAddress_t(IPAddress iPAddress)
{
	private long m_ip0 = 0L;

	private long m_ip1 = 0L;

	private ESteamIPType m_eType = ESteamIPType.k_ESteamIPTypeIPv4;

	public IPAddress ToIPAddress()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public ESteamIPType GetIPType()
	{
		return ESteamIPType.k_ESteamIPTypeIPv4;
	}

	public bool IsSet()
	{
		return false;
	}
}
