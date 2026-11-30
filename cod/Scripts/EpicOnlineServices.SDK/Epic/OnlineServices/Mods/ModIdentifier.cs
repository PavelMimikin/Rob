using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods
{
	public struct ModIdentifier
	{
		public Utf8String NamespaceId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ItemId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ArtifactId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Title
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Version
		{
			[IsReadOnly]
			get;
			set; }
	}
}
