using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct RegisterPeerOptions
	{
		public IntPtr PeerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonClientType ClientType
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonClientPlatform ClientPlatform
		{
			[IsReadOnly]
			get;
			set; }

		public uint AuthenticationTimeout
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccountId_DEPRECATED
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String IpAddress
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId PeerProductUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
