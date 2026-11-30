using UnityEngine;

namespace Game.Battle.EntityModel.Plot.Builder.Outbuilding
{
	public class MethLaboratoryView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform LabSmokeParent { get; private set; }

		private void OnDrawGizmos()
		{
		}
	}
}
