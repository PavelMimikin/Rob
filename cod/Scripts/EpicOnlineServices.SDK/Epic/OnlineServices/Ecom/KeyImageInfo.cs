using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct KeyImageInfo
	{
		public Utf8String Type
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Url
		{
			[IsReadOnly]
			get;
			set; }

		public uint Width
		{
			[IsReadOnly]
			get;
			set; }

		public uint Height
		{
			[IsReadOnly]
			get;
			set; }
	}
}
