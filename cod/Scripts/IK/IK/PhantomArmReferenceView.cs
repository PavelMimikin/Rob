using UnityEngine;

namespace IK
{
	public sealed class PhantomArmReferenceView : ManualBehaviour
	{
		[SerializeField]
		private Transform _source;

		[SerializeField]
		private Transform _reference;

		public override void ManualUpdate()
		{
		}
	}
}
