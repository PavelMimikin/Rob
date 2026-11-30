using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UVTransformCommand : UVPositionCommand
	{
		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		[field: SerializeField]
		public Vector2 Pos { get; set; }

		[field: SerializeField]
		public float Rot { get; set; }

		[field: SerializeField]
		public Vector2 Scale { get; set; }

		[field: SerializeField]
		public Vector2 PivotPos { get; set; }

		[field: SerializeField]
		public float WorldSnap { get; set; }

		[field: SerializeField]
		public float IncreamentSnap { get; set; }

		[field: SerializeField]
		public Vector2 PixelSize { get; set; }

		[field: SerializeField]
		public bool CenterPixel { get; set; }

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public void UpdatePosition(bool isRedoing)
		{
		}

		private UVTransformCommand()
		{
		}

		public UVTransformCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inUVIDs, int uvChannel = -1)
		{
		}

		public UVTransformCommand(UModelerXEditableMesh modelerMesh, int inFaceID, int uvChannel)
		{
		}

		public UVTransformCommand(UModelerXEditableMesh modelerMesh, IEnumerable<int> inUVIDs, Vector2 inPivotPos)
		{
		}
	}
}
