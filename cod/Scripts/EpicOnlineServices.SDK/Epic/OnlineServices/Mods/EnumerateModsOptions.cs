using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods
{
	public struct EnumerateModsOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ModEnumerationType Type
		{
			[IsReadOnly]
			get;
			set; }
	}
}
