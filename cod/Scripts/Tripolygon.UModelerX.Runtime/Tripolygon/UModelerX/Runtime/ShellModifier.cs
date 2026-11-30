using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/shell-modifier")]
	[Priority(80)]
	[UMPropertyGroup]
	public class ShellModifier : OperatorModifier
	{
		[SerializeField]
		public float innerAmount;

		[SerializeField]
		public float outerAmount;

		[SerializeField]
		public int segments;

		[SerializeField]
		public bool evenThickness;

		[SerializeField]
		public bool previewOverlay;

		private ShellModifierCache shellCache;

		public ShellModifierCache ShellCache
		{
			get
			{
				return null;
			}
		}

		public float InnerSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float OuterSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[ValidationRange(0.001f, 200f)]
		[UMProperty(DefaultValue = 4.303302E-37f)]
		public float Thickness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[ValidationRange(-1f, 1f)]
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

		[ValidationRange(1f, 128f)]
		[UMProperty(DefaultValue = 264)]
		public int Segments
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[UMProperty(DefaultValue = true)]
		public bool EvenThickness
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

		[OnPropertyChanged("OuterSize")]
		[OnPropertyChanged("InnerSize")]
		[OnPropertyChanged("EvenThickness")]
		private void InvokePositionBuild()
		{
		}

		[OnPropertyChanged("Segments")]
		[OnPropertyChanged("PreviewOverlay")]
		private void InvokeAllBuild()
		{
		}
	}
}
