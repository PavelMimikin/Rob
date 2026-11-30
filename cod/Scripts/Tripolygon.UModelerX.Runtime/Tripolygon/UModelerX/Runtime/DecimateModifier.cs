using System;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/decimate-modifier")]
	[Priority(20)]
	[UMPropertyGroup]
	public class DecimateModifier : OperatorModifier
	{
		[Serializable]
		public struct Properties
		{
			public bool PreserveBorderEdges;

			public bool PreserveUVSeamEdges;

			public bool PreserveUVFoldoverEdges;

			public bool PreserveSurfaceCurvature;

			public bool EnableSmartLink;

			public int MaxIterationCount;

			public float Agressiveness;

			public float Ratio;

			public bool PreviewOverlay;

			public bool BuildOnChange;

			public float BorderEdgeAngleThreshold;
		}

		public class DecimateModifierCache
		{
			private EditorMeshes editorMeshes;

			private UModelerXEditableMesh modeler;

			private EdMesh edMesh;

			public void Init()
			{
			}

			public void Build(UModelerXEditableMesh modeler, EdMesh mesh)
			{
			}

			public void Render(EdElemSelection edElemSelection)
			{
			}
		}

		public Properties properties;

		private DecimateModifierCache decimateCache;

		public DecimateModifierCache DecimateCache
		{
			get
			{
				return null;
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public bool PreserveBorderEdges
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(90f, 180f)]
		public float BorderEdgeAngleThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public bool PreserveSurfaceCurvature
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public bool EnableSmartLink
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public bool PreserveUVSeamEdges
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		public bool PreserveUVFoldoverEdges
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(1f, 100f)]
		public int MaxIterationCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 1f)]
		public float Agressiveness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = 4.1723112E-08f)]
		[ValidationRange(0f, 1f)]
		public float Ratio
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = true)]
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

		[UMProperty(DefaultValue = true)]
		public bool BuildOnChange
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		public override EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint)
		{
			return null;
		}

		private void BuildOverlayMesh(EdMesh decimatedMesh)
		{
		}

		public override EdMesh Operate(EdMesh inputMesh, EdBuildHint hint)
		{
			return null;
		}

		[DependencyProperty("PreviewOverlay")]
		public void UpdateOverlay()
		{
		}

		[DependencyProperty("PreserveBorderEdges")]
		[DependencyProperty("PreserveUVSeamEdges")]
		[DependencyProperty("PreserveUVFoldoverEdges")]
		[DependencyProperty("PreserveSurfaceCurvature")]
		[DependencyProperty("EnableSmartLink")]
		[DependencyProperty("MaxIterationCount")]
		[DependencyProperty("Agressiveness")]
		[DependencyProperty("Ratio")]
		[DependencyProperty("BorderEdgeAngleThreshold")]
		[SupressWarning]
		private void InvokeBuild()
		{
		}

		public void Build()
		{
		}
	}
}
