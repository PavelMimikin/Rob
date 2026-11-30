using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class GameObjectDelegate
	{
		public delegate Object CreateObjectDelegate(Object unityObject, Transform parent, bool worldPositionStay, string undoName);

		public delegate Component AddComponentDelegate(GameObject gameObject, Type type);

		public delegate void DestroyObjectDelegate(Object unityObject);

		public delegate void RecordObjectDelegate(Object unityObject, string undoName);

		public delegate void RecordCompleteObjectDelegate(Object unityObject, string undoName);

		public delegate void SetTransformParentDelegate(Transform transform, Transform newParent, bool worldPositionStay, string undoName);

		public static CreateObjectDelegate CreateObject;

		public static AddComponentDelegate AddComponent;

		public static DestroyObjectDelegate DestroyObject;

		public static RecordObjectDelegate RecordObject;

		public static RecordCompleteObjectDelegate RecordCompleteObject;

		public static SetTransformParentDelegate SetTransformParent;
	}
}
