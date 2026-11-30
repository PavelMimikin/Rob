using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions
{
	public struct PlayerSanction
	{
		public long TimePlaced
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Action
		{
			[IsReadOnly]
			get;
			set; }

		public long TimeExpires
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ReferenceId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
