using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct AddExternalIntegrityCatalogOptions
	{
		public Utf8String PathToBinFile
		{
			[IsReadOnly]
			get;
			set; }
	}
}
