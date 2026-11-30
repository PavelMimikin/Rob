using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tripolygon.UModelerX.Runtime
{
	public class UMXObjectManager : MonoBehaviour
	{
		[Serializable]
		internal class UModelerXObjectManageData
		{
			[SerializeField]
			internal UModelerXEditableMesh editableMesh;

			[SerializeField]
			internal Scene scene;

			[SerializeField]
			internal bool removeObject;

			[SerializeField]
			internal List<Object> assetDataList;

			public UModelerXObjectManageData(UModelerXEditableMesh editableMesh)
			{
			}
		}

		[SerializeField]
		private List<UModelerXObjectManageData> umodelerXObjectsManageData;

		private static UMXObjectManager mananger;

		internal List<UModelerXObjectManageData> GetScenesObject(Scene scene)
		{
			return null;
		}

		internal void ClearUnloadScenesObject()
		{
		}

		internal void ClearScenesObject(Scene scene)
		{
		}

		internal void AddManageData(UModelerXObjectManageData manageData)
		{
		}

		internal UModelerXObjectManageData GetUModelerXObjectManageData(UModelerXEditableMesh editableMesh)
		{
			return null;
		}

		internal UModelerXObjectManageData GetUModelerXObjectManageData(SourceMesh sourceMesh)
		{
			return null;
		}

		public static UMXObjectManager GetObjectMananger()
		{
			return null;
		}
	}
}
