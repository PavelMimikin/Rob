using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods
{
	public struct UpdateModOptions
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
