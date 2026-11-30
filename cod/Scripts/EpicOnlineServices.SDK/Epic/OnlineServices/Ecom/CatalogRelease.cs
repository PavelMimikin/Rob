using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct CatalogRelease
	{
		public Utf8String[] CompatibleAppIds
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] CompatiblePlatforms
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ReleaseNote
		{
			[IsReadOnly]
			get;
			set; }
	}
}
