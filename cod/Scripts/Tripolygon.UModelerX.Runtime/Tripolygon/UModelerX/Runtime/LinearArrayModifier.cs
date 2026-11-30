using System;
using System.ComponentModel;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier]
	[Priority(100)]
	[UMPropertyGroup]
	public class LinearArrayModifier : OperatorModifier
	{
		[Serializable]
		public struct Properties
		{
			public LengthType lengthType;

			public int batchCount;

			public Vector3 direction;

			public float length;
		}

		private PatternType controlType;

		public Properties properties;

		private EdMesh edOutMesh;

		public Vector3 point;

		[UMProperty(DisplayName = "Length Type", DefaultValue = (LengthType)1918117717)]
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

		[UMProperty(DisplayName = "Pattern", DefaultValue = (PatternType)1918117973)]
		public PatternType PatternType
		{
			get
			{
				return PatternType.Directional;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = "\r0.0, 0.0, 0.0", Category = "Directional")]
		[DependencyProperty("Offset")]
		public Vector3 Direction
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

		[UMProperty(DefaultValue = "\r0.0, 0.0, 0.0", Category = "Axis")]
		public Vector3 Offset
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

		[ValidationRange(0.01f, 1000f)]
		[UMProperty(/*Could not decode attribute arguments.*/)]
		[DependencyProperty("Offset")]
		[BaseEditor]
		public float Length
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[ValidationRange(2f, 1000f)]
		[UMProperty(DisplayName = "Batch Count", DefaultValue = 520)]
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
