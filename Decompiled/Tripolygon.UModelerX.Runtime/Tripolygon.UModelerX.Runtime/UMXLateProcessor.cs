using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public static class UMXLateProcessor
{
	public struct LateEdMeshBuildSlot
	{
		public readonly UModelerXEditableMesh modelerMesh = null;

		public readonly IUMXBuildObject buildObject = null;

		public readonly UMXCommandModificationType modificationType = UMXCommandModificationType.None;

		public EdBuildHint buildHint = EdBuildHint.None;

		public EdBuildVersion? buildVersion = null;

		public LateEdMeshBuildSlot(UModelerXEditableMesh inModeler, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint)
		{
		}

		public LateEdMeshBuildSlot(UModelerXEditableMesh inModeler, IUMXBuildObject inBuildObject, UMXCommandModificationType inModificationType, EdBuildHint inBuildHint, EdBuildVersion edBuildVersion)
		{
		}

		public void AddModifier(EdBuildHint buildHint)
		{
		}
	}

	public interface ILateEdMeshModified
	{
		void OnLateEdMeshModified(EdMesh edMesh, UMXCommandModificationType modificationType);
	}

	public struct LateEdMeshModifiedSlot(EdMesh inEdMesh, UMXCommandModificationType inModificationType, ILateEdMeshModified inOnLateEdMeshModified)
	{
		public readonly EdMesh edMesh = null;

		public readonly UMXCommandModificationType modificationType = UMXCommandModificationType.None;

		public readonly ILateEdMeshModified onLateEdMeshModified = null;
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
