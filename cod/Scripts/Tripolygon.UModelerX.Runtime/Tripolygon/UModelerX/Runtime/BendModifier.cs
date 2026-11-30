using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/bend-modifier")]
	[Priority(10)]
	[UMPropertyGroup]
	public class BendModifier : OperatorModifier
	{
		public enum EBendAxis
		{
			X = 0,
			Y = 1,
			Z = 2
		}

		[Serializable]
		public struct Properties
		{
			public float Angle;

			public float Direction;

			public EBendAxis BendAxis;

			public bool LimitEffect;

			public float UpperLimit;

			public float LowerLimit;

			public Vector3 Pivot;
		}

		public Properties properties;

		[UMProperty(DefaultValue = 1.7E-44f)]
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

		[UMProperty(DefaultValue = 1.7E-44f)]
		public float Direction
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[SelectionGridEditor(ColumnCount = 3)]
		[UMProperty(DefaultValue = (EBendAxis)1918120789)]
		public EBendAxis BendAxis
		{
			get
			{
				return EBendAxis.X;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = true)]
		public bool LimitEffect
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = 1.7E-44f)]
		public float UpperLimit
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = 1.7E-44f)]
		public float LowerLimit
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
		public Vector3 Pivot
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

		[DependencyProperty("Angle")]
		[DependencyProperty("Direction")]
		[DependencyProperty("BendAxis")]
		[DependencyProperty("LimitEffect")]
		[DependencyProperty("UpperLimit")]
		[DependencyProperty("LowerLimit")]
		[DependencyProperty("Pivot")]
		[SupressWarning]
		private void InvokeBuild()
		{
		}
	}
}
