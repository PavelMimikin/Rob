using System;

namespace Network.Config;

public class NetworkConfig
{
	public TimeSpan HttpTimeout { get; }

	public TimeSpan NetworkPeerTimeout { get; }

	public TimeSpan AuthTokenAttemptDelay { get; }

	public TimeSpan SteamAuthTicketTimeout { get; }

	public TimeSpan DnsTimeout { get; }

	public int DnsAttemptsCount { get; }

	public TimeSpan DnsAttemptDelay { get; }

	public TimeSpan HostStopTimeout { get; }

	public int UdpDefaultPing { get; }

	public int UdpMaxConnections { get; }

	public TimeSpan UdpUpdateTime { get; }

	public TimeSpan UdpTimeoutMinimum { get; }

	public TimeSpan UdpTimeoutMaximum { get; }

	public TimeSpan UdpThrottleInterval { get; }

	public TimeSpan NonBattleUdpPingInterval { get; }

	public TimeSpan BattleUdpPingInterval { get; }

	public bool UdpIsChecksumEnabled { get; }

	public bool UdpIsCompressionEnabled { get; }

	public bool UdpIsStatisticEnabled { get; }

	public TimeSpan UdpStatisticUpdateTime { get; }

	public int GameRequestAttemptsCount { get; }

	public TimeSpan GameRequestAttemptDelay { get; }

	public int UdpConnectAttemptsCount { get; }

	public TimeSpan UdpConnectAttemptDelay { get; }

	public TimeSpan UdpUnstableDirectConnectionTime { get; }
}
