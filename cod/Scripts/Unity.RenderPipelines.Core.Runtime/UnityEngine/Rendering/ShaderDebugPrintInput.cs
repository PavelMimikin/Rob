using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	public struct ShaderDebugPrintInput
	{
		public Vector2 pos
		{
			[IsReadOnly]
			get;
			set; }

		public bool leftDown
		{
			[IsReadOnly]
			get;
			set; }

		public bool rightDown
		{
			[IsReadOnly]
			get;
			set; }

		public bool middleDown
		{
			[IsReadOnly]
			get;
			set; }

		public string String()
		{
			return null;
		}
	}
}
