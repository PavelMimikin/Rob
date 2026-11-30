using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[UMPropertyGroup("UModelerX", Category = "Modeling")]
	[UMSettings]
	[Priority(20)]
	public static class OverlayEdMeshSettings
	{
		private static readonly PropertiesObject obj;

		private static float vertexPickingRange;

		private static float edgePickingRange;

		private static float vertexOverlaySize;

		private static Color vertexColor;

		private static Color edgeColor;

		private static Color selectedColor;

		private static Color highlightColor;

		private static Color seamColor;

		private static Color sharpEdgeColor;

		private static Color deformBrushColor;

		private static Color edgeConstraintActiveDirectionColor;

		private static Color edgeConstraintDragPreviewColor;

		private static float wireframeThick;

		private static float selectedWireframeThick;

		private static bool xRayBackFace;

		[UMProperty(DisplayName = "Vertex Picking Range", DefaultValue = 1.0842037E-19f)]
		[ValidationRange(1f, 100f)]
		[AffectsSceneView]
		public static float VertexPickingRange
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Edge Picking Range", DefaultValue = -1.0842037E-19f)]
		[ValidationRange(1f, 100f)]
		[AffectsSceneView]
		public static float EdgePickingRange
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
		[ValidationRange(0f, 50f)]
		[AffectsSceneView]
		public static float VertexOverlaySize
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
		[AffectsSceneView]
		public static Color VertexColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color EdgeColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color SelectedColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color HighlightColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color SeamColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color SharpEdgeColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color DeformBrushColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color EdgeConstraintActiveDirectionColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[AffectsSceneView]
		public static Color EdgeConstraintDragPreviewColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		[UMProperty(/*Could not decode attribute arguments.*/)]
		[ValidationRange(0f, 5f)]
		[AffectsSceneView]
		public static float WireframeThick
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
		[ValidationRange(0f, 5f)]
		[AffectsSceneView]
		[DependencyProperty("WireframeThick")]
		public static float SelectedWireframeThick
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
		public static bool XRayBackface
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static Color SoftSelectionLowColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public static Color SoftSelectionHighColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public static event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		static OverlayEdMeshSettings()
		{
		}

		private static void InvokePropertyChangedEvent(string propertyName)
		{
		}
	}
}
