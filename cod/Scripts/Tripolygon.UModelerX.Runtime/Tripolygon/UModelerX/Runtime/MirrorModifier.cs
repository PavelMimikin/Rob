using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/mirror-modifier")]
	[Priority(60)]
	[UMPropertyGroup]
	public class MirrorModifier : OperatorModifier
	{
		[Serializable]
		public struct Properties
		{
			public MirrorAxis mirrorAxis;

			public bool flip;

			[Range(0f, 360f)]
			public int angle;

			public float distance;

			public bool displayOverlayInSourceMesh;

			public MirrorOriginType mirrorOriginType;
		}

		private MirrorPickingMesh pickingMesh;

		public EdElemSelection mirrorSelection;

		[SerializeField]
		public bool mirrorInit;

		[SerializeField]
		public Vector3 mirrorPlaneInitCenter;

		[SerializeField]
		public Vector3[] PlaneRect;

		[SerializeField]
		public bool IsGrobal;

		public Properties properties;

		private EdMesh edOutMesh;

		public PlaneEx MirrorPlane
		{
			get
			{
				return default(PlaneEx);
			}
		}

		public MirrorPickingMesh PickingMesh
		{
			get
			{
				return null;
			}
		}

		public Vector3 MirrorPlaneNormal
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MirrorPlaneCenter
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public float MirrorDistance
		{
			get
			{
				return 0f;
			}
		}

		[SelectionGridEditor(ColumnCount = 3)]
		[UMProperty(DefaultValue = (MirrorAxis)1918117717)]
		public MirrorAxis MirrorAxis
		{
			get
			{
				return MirrorAxis.X;
			}
			set
			{
			}
		}

		[SelectionGridEditor(ColumnCount = 2)]
		[UMProperty(DefaultValue = (MirrorOriginType)1918119253)]
		[AffectsSceneView]
		public MirrorOriginType MirrorOriginType
		{
			get
			{
				return MirrorOriginType.Local;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = true)]
		public bool Flip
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
		[AffectsSceneView]
		public bool DisplayOverlayInSourceMesh
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(DisplayName = "Angle along Y", DefaultValue = 8)]
		[ValidationRange(0f, 360f)]
		public int Angle
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = 1.7E-44f)]
		public float Distance
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		protected override void OnInitialize()
		{
		}

		private void UMXCommandService_Executed(object sender, UMXCommandExecutedEventArgs e)
		{
		}

		protected override void OnRelease()
		{
		}

		public override EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		public override EdElemSelection GetSelection()
		{
			return null;
		}

		public void UpdateMirrorPlane(EdMesh inputMesh)
		{
		}

		public void UpdateMirrorBuild()
		{
		}

		public void UpdateMirrorDistance()
		{
		}

		public void ResetAABB()
		{
		}

		public AABB CalculateBoundBox()
		{
			return default(AABB);
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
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

		protected override void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected override void OnTransformAllElement(Matrix4x4 applyMatrix4x4)
		{
		}

		protected override void OnEnabled(EventArgs e)
		{
		}

		private void OnTransform()
		{
		}

		protected override void OnDisabled(EventArgs e)
		{
		}
	}
}
