using System;
using Tripolygon.UModeler.Models;
using UMX3rdParty.OpenSubdiv;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/subdivide-modifier")]
	[Priority(90)]
	[UMPropertyGroup(typeof(SubdivideModifier))]
	public class SubdivideModifier : OperatorModifier
	{
		[SerializeField]
		private int Level;

		[SerializeField]
		private OpenSubdiv.VtxBoundaryInterpolation interpolation;

		[SerializeField]
		private OpenSubdiv.FVarLinearInterpolation fVarLinearInterpolation;

		[SerializeField]
		private bool autoSmoothingGroup;

		[SerializeField]
		private bool previewOverlay;

		private SubdivideModifierCache modifierCache;

		private EditorMeshes subdividedEditorMeshes;

		[ValidationSet(new object[] { 0, 1, 2, 3, 4, 5 })]
		[SelectionGridEditor(ColumnCount = 6)]
		[UMProperty]
		[UMMetadata("independentCommand", true)]
		public int SubdivisionLevel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = (OpenSubdiv.VtxBoundaryInterpolation)1297431125)]
		public OpenSubdiv.VtxBoundaryInterpolation Interpolation
		{
			get
			{
				return (OpenSubdiv.VtxBoundaryInterpolation)0;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "UV Interpolation")]
		public OpenSubdiv.FVarLinearInterpolation LinearInterpolation
		{
			get
			{
				return OpenSubdiv.FVarLinearInterpolation.None;
			}
			set
			{
			}
		}

		[UMProperty]
		public bool AutoSmoothingGroup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty]
		[AffectsSceneView]
		public bool PreviewOverlay
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		internal void SetModifierData(int level, OpenSubdiv.VtxBoundaryInterpolation interpolation, OpenSubdiv.FVarLinearInterpolation fVarLinearInterpolation, bool autoSmoothingGroup)
		{
		}

		public override EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		[OnPropertyChanged("SubdivisionLevel")]
		[OnPropertyChanged("Interpolation")]
		[OnPropertyChanged("LinearInterpolation")]
		[OnPropertyChanged("AutoSmoothingGroup")]
		private void InvokeBuild()
		{
		}

		[OnPropertyChanged("PreviewOverlay")]
		private void OnPreviewOverlayChanged()
		{
		}

		private void BuildOverlay(EdMesh subdividedMesh)
		{
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		public override void ResetCache()
		{
		}

		public override EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint)
		{
			return null;
		}

		public override EdMesh Operate(EdMesh inputMesh, EdBuildHint hint)
		{
			return null;
		}
	}
}
