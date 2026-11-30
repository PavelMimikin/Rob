using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerSpawnOptions
	{
		public IntPtr SpawnedPlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public uint TeamId
		{
			[IsReadOnly]
			get;
			set; }

		public uint CharacterId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
