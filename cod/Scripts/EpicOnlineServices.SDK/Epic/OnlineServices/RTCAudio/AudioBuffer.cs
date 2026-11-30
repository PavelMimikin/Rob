using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AudioBuffer
	{
		public short[] Frames
		{
			[IsReadOnly]
			get;
			set; }

		public uint SampleRate
		{
			[IsReadOnly]
			get;
			set; }

		public uint Channels
		{
			[IsReadOnly]
			get;
			set; }
	}
}
