using System.Runtime.CompilerServices;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct GetSystemRequirementStatusOptions
	{
		public AntiCheatCommonClientSystemConfig ClientSystemConfig
		{
			[IsReadOnly]
			get;
			set; }

		public uint OutReasonLength
		{
			[IsReadOnly]
			get;
			set; }
	}
}
