using System;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	[UMXModifier(DocumentUrl = "modeling/push-modifier")]
	[Priority(70)]
	[UMPropertyGroup]
	public class PushModifier : OperatorModifier
	{
		[SerializeField]
		private float pushSize;

		[ValidationRange(-100f, 100f)]
		[UMProperty(DefaultValue = -4.303302E-37f)]
		public float PushSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void SetPushSize(float pushSize)
		{
		}

		[OnPropertyChanged("PushSize")]
		private void OnPushSizeChanged()
		{
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		internal void SetModifierData(float pushSize)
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
