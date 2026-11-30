using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureSourceMesh : ScriptableObject
	{
		[SerializeField]
		private EdMesh edMesh;

		[SerializeField]
		private string sourceGUID;

		[SerializeField]
		[FormerlySerializedAs("lastOperatedBuidVersion")]
		private DataStructureEdBuildVersion lastOperatedBuildVersion;

		[SerializeField]
		private RenderableMesh renderableMesh;

		[SerializeField]
		private EdElemSelection elemSelection;

		public List<string> materialsPath;

		[SerializeField]
		private bool enableRiggingData;

		[SerializeField]
		private DataStructureRiggingData riggingData;

		[SerializeField]
		public List<int> SelectedIDs;

		[SerializeField]
		public int LastClickedID;

		[SerializeField]
		public List<int> ExpandedIDs;

		public List<TexturePaintData> texturepaintdata;

		internal void Deserialize(SourceMesh sourceMesh)
		{
		}
	}
}
