using System.Runtime.CompilerServices;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct Rect
	{
		[Key(0)]
		public float x
		{
			[IsReadOnly]
			get;
			set; }

		[Key(1)]
		public float y
		{
			[IsReadOnly]
			get;
			set; }

		[Key(2)]
		public float width
		{
			[IsReadOnly]
			get;
			set; }

		[Key(3)]
		public float height
		{
			[IsReadOnly]
			get;
			set; }

		[SerializationConstructor]
		public Rect(float x, float y, float width, float height)
		{
			this.x = 0f;
			this.y = 0f;
			this.width = 0f;
			this.height = 0f;
		}

		public Rect(Vector2 position, Vector2 size)
		{
			x = 0f;
			y = 0f;
			width = 0f;
			height = 0f;
		}

		public Rect(Rect source)
		{
			x = 0f;
			y = 0f;
			width = 0f;
			height = 0f;
		}
	}
}
