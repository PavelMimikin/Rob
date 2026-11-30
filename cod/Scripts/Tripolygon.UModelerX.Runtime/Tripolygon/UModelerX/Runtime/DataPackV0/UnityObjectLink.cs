using Tripolygon.UModelerX.Runtime.MessagePack;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct UnityObjectLink
	{
		[Key(0)]
		public string unityGUID;

		[Key(1)]
		public long unityLocalFileID;

		[Key(2)]
		public string unityPath;

		public void Serialize(Object unityObject)
		{
		}

		public void Deserialize(out Object unityObject)
		{
			unityObject = null;
		}

		public void Deserialize<T>(out T unityObject) where T : Object
		{
			unityObject = default(T);
		}
	}
}
