using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerUseWeaponOptions
	{
		public LogPlayerUseWeaponData? UseWeaponData
		{
			[IsReadOnly]
			get;
			set; }
	}
}
