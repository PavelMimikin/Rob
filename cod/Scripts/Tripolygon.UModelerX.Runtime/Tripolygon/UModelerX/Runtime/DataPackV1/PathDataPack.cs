using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct PathDataPack
	{
		[Key(0)]
		public string[] pathNames;

		public bool IsEmpty()
		{
			return false;
		}

		public void Serialize(PathData pathDataPack)
		{
		}

		public void Deserialize(ref PathData pathDataPack)
		{
		}
	}
}
