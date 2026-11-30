using UnityEngine;

namespace UnityMeshSimplifier
{
	[AddComponentMenu(null)]
	internal class LODBackupComponent : MonoBehaviour
	{
		[SerializeField]
		private Renderer[] originalRenderers;

		public Renderer[] OriginalRenderers
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
