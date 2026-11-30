using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public struct AddProgressionOptions
	{
		public uint SnapshotId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Value
		{
			[IsReadOnly]
			get;
			set; }
	}
}
