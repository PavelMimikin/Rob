using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct EdFaceUVParamDataPack
	{
		[Key(0)]
		public int faceID;

		[Key(1)]
		public int[] uvParameterType;

		[Key(2)]
		public int[] uvChannel;

		[Key(3)]
		public Vector2[] uvShifts;

		[Key(4)]
		public Vector2[] uvScales;

		[Key(5)]
		public float[] uvRotations;

		public void Serialize(EdFaceUVParam faceUVParam)
		{
		}

		public EdFaceUVParam Deserialize()
		{
			return default(EdFaceUVParam);
		}
	}
}
