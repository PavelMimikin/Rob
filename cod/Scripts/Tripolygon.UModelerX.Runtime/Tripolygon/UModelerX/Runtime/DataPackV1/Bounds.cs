using System.Runtime.CompilerServices;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct Bounds
	{
		[Key(0)]
		public Vector3 center
		{
			[IsReadOnly]
			get;
			set; }

		[IgnoreMember]
		public Vector3 extents
		{
			[IsReadOnly]
			get;
			set; }

		[Key(1)]
		public Vector3 size
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		[SerializationConstructor]
		public Bounds(Vector3 center, Vector3 size)
		{
			this.center = default(Vector3);
			extents = default(Vector3);
		}
	}
}
