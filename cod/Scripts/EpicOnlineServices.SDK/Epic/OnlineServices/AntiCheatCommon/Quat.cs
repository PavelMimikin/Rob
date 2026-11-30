using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct Quat
	{
		public float w
		{
			[IsReadOnly]
			get;
			set; }

		public float x
		{
			[IsReadOnly]
			get;
			set; }

		public float y
		{
			[IsReadOnly]
			get;
			set; }

		public float z
		{
			[IsReadOnly]
			get;
			set; }
	}
}
