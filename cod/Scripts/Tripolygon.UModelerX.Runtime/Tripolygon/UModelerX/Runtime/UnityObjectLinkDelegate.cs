using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class UnityObjectLinkDelegate
	{
		public delegate Object GetObjectFromLinkDataDelegate(string unityGUID, long unityLocalFileID, string unityPath);

		public delegate bool GetLinkDataFromObjectDelegate(Object targetObject, out string unityGUID, out long unityLocalFileID, out string unityPath);

		public static GetObjectFromLinkDataDelegate GetObjectFromLinkData;

		public static GetLinkDataFromObjectDelegate GetLinkDataFromObject;
	}
}
