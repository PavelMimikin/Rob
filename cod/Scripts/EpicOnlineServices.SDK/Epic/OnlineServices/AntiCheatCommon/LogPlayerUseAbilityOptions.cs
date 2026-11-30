using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerUseAbilityOptions
	{
		public IntPtr PlayerHandle
		{
			[IsReadOnly]
			get;
			set; }

		public uint AbilityId
		{
			[IsReadOnly]
			get;
			set; }

		public uint AbilityDurationMs
		{
			[IsReadOnly]
			get;
			set; }

		public uint AbilityCooldownMs
		{
			[IsReadOnly]
			get;
			set; }
	}
}
