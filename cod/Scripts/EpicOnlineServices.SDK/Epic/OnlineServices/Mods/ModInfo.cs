using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods
{
	public struct ModInfo
	{
		public ModIdentifier[] Mods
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
