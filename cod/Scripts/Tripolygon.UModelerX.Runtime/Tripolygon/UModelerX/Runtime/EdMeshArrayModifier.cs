using System.ComponentModel;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class EdMeshArrayModifier : OperatorModifier
	{
		public enum ELengthType
		{
			Total = 0,
			Interval = 1
		}

		[SerializeField]
		private LinearArrayPickingMesh pickingMesh;

		public LinearArrayPickingMesh PickingMesh
		{
			get
			{
				return null;
			}
		}

		public ArraySelection ArraySelection { get; set; }

		protected override void OnEnter()
		{
		}

		public override EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		protected void InitSelectionHighlight()
		{
		}

		public override EdElemSelection GetSelection()
		{
			return null;
		}

		protected override void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected override void OnInitialize()
		{
		}

		protected override void OnAfterDeserialize()
		{
		}

		public EdMesh GetPickingMesh()
		{
			return null;
		}
	}
}
