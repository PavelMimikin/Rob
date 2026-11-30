using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct UModelerXEditableMeshOptionDataPack
	{
		[Key(0)]
		public string[] optionNames;

		[Key(1)]
		public string[] optionValues;

		public void Serialize(UModelerXEditableMeshOptions options)
		{
		}

		private bool TryGetOptionValue(string optionName, out string optionValue)
		{
			optionValue = null;
			return false;
		}

		public void Deserialize(ref UModelerXEditableMeshOptions options)
		{
		}
	}
}
