using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods
{
	public struct InstallModOptions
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

		public bool RemoveAfterExit
		{
			[IsReadOnly]
			get;
			set; }
	}
}
