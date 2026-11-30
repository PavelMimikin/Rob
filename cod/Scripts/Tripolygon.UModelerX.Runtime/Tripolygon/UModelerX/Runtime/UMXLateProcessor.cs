using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class UMXLateProcessor
	{
		public struct LateEdMeshBuildSlot
		{
			public readonly UModelerXEditableMesh modelerMesh;

			public readonly IUMXBuildObject buildObject;

			public readonly UMXCommandModificationType modificationType;

			public EdBuildHint buildHint;

			public EdBuildVersion? buildVersion;

			public LateEdMeshBuildSlot(UModelerXEditableMesh inModeler, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint)
			{
				modelerMesh = null;
				buildObject = null;
				modificationType = UMXCommandModificationType.None;
				buildHint = EdBuildHint.None;
				buildVersion = null;
			}

			public LateEdMeshBuildSlot(UModelerXEditableMesh inModeler, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint, EdBuildVersion edBuildVersion)
			{
				modelerMesh = null;
				buildObject = null;
				modificationType = UMXCommandModificationType.None;
				buildHint = EdBuildHint.None;
				buildVersion = null;
			}

			public void AddModifier(EdBuildHint buildHint)
			{
			}
		}

		public interface ILateEdMeshModified
		{
			void OnLateEdMeshModified(EdMesh edMesh, UMXCommandModificationType modificationType);
		}

		public struct LateEdMeshModifiedSlot
		{
			public readonly EdMesh edMesh;

			public readonly UMXCommandModificationType modificationType;

			public readonly ILateEdMeshModified onLateEdMeshModified;

			public LateEdMeshModifiedSlot(EdMesh inEdMesh, UMXCommandModificationType inModificationType, ILateEdMeshModified inOnLateEdMeshModified)
			{
				edMesh = null;
				modificationType = UMXCommandModificationType.None;
				onLateEdMeshModified = null;
			}
		}

		private static readonly Dictionary<UModelerXEditableMesh, LateEdMeshBuildSlot> lateEdMeshBuildSlots;

		private static readonly Dictionary<ILateEdMeshModified, LateEdMeshModifiedSlot> lateEdMeshModifiedSlots;

		private static readonly List<Object> lateDestoryObjectQueue;

		public static void ExecuteAllLateProcesses()
		{
		}

		private static void ExecuteLateDestroyObjects()
		{
		}

		private static void ExecuteLateEdMeshBuild()
		{
		}

		private static void ExecuteLateEdMeshModified()
		{
		}

		public static void EnqueueObjectToDestoryQueue(Object obj)
		{
		}

		public static void EnqueueLateEdMeshBuilding(UModelerXEditableMesh modelerMesh, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint)
		{
		}

		public static void EnqueueLateEdMeshBuilding(UModelerXEditableMesh modelerMesh, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint, EdBuildVersion edBuildVersion)
		{
		}

		public static void EnqueueLateEdMeshModified(EdMesh edMesh, UMXCommandModificationType modificationType, ILateEdMeshModified onEdMeshModified)
		{
		}

		public static void Update()
		{
		}
	}
}
