using System;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct RegisterClientOptions
	{
		public IntPtr ClientHandle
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

		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public int Reserved01
		{
			[IsReadOnly]
			get;
			set; }

		public int Reserved02
		{
			[IsReadOnly]
			get;
			set; }
	}
}
