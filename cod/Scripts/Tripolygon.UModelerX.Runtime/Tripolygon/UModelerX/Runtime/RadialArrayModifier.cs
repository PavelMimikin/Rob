using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier]
	[Priority(110)]
	[UMPropertyGroup]
	public class RadialArrayModifier : OperatorModifier
	{
		public enum ERotateAxis
		{
			X = 0,
			Y = 1,
			Z = 2
		}

		[Serializable]
		public struct Properties
		{
			public ERotateAxis rotateAxis;

			public LengthType lengthType;

			public Vector3 normalizedDirection;

			public int batchCount;

			public float offset;

			public float angle;

			public bool reverseRotation;

			public bool rotationConstraints;
		}

		private Vector3[] AxisVectors;

		private Color[] AxisColors;

		public Properties properties;

		public Vector3 pivot;

		private EdMesh edOutMesh;

		[UMProperty(DisplayName = "Angle Type", DefaultValue = (LengthType)1918117717)]
		public LengthType LengthType
		{
			get
			{
				return LengthType.Total;
			}
			set
			{
			}
		}

		[SelectionGridEditor(ColumnCount = 3)]
		[UMProperty(DefaultValue = (ERotateAxis)1918123093)]
		public ERotateAxis RotateAxis
		{
			get
			{
				return ERotateAxis.X;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = 1.7E-44f)]
		public float Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[ValidationRange(0f, 360f)]
		[UMProperty(DefaultValue = -1.1920946E-07f)]
		public float Angle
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
		public bool ReverseRotation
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
		public bool RotationConstraints
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[ValidationRange(2f, 1000f)]
		[UMProperty(DefaultValue = 520)]
		[BaseEditor]
		public int BatchCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Vector3 NormalizedDirection
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public Vector3 CurrentAxisVector
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Color CurrentAxisColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public Vector3 CurrentRightVector
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Color CurrentRIghtColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public override EdMesh Operate(EdMesh inputMesh, EdBuildHint hint)
		{
			return null;
		}

		public override EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint)
		{
			return null;
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		protected override void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}
	}
}
