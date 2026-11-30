using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct FFDModifierPropertiesDataPack
	{
		[Key(0)]
		public Vector3[] Points;

		[Key(1)]
		public Vector3 BoundMin;

		[Key(2)]
		public Vector3 BoundMax;

		public void Serialize(FFDModifier.Properties properties)
		{
		}

		public void Deserialize(ref FFDModifier.Properties properties)
		{
		}
	}
}
