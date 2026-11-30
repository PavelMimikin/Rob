using UnityEngine;

namespace Utils.ShinySSRR.Runtime.Extension
{
	public class CarReflectionRenderersController : MonoBehaviour
	{
		[SerializeField]
		private Transform[] _originals;

		[SerializeField]
		private Transform[] _reflections;

		public void LateUpdate()
		{
		}
	}
}
