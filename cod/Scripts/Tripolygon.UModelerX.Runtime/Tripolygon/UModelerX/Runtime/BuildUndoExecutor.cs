using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal sealed class BuildUndoExecutor : ScriptableObject, ISerializationCallbackReceiver
	{
		[field: SerializeField]
		private UModelerXEditableMesh modelerMesh { get; set; }

		[field: SerializeField]
		private EdBuildHint buildHint { get; set; }

		[field: SerializeField]
		private EdBuildVersion backupBuildVersion { get; set; }

		[field: SerializeField]
		private bool isUndo { get; set; }

		[field: SerializeField]
		private EdBuildVersion redoBuildVersion { get; set; }

		public static void Build(UModelerXEditableMesh inModelerMesh, EdBuildHint inBuildHint, bool topologyChanged = false)
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
