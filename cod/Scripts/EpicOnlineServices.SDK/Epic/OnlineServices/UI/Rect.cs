using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct Rect
	{
		public int X
		{
			[IsReadOnly]
			get;
			set; }

		public int Y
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
