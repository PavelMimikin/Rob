using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods
{
	public struct UninstallModOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ModIdentifier? Mod
		{
			[IsReadOnly]
			get;
			set; }
	}
}
