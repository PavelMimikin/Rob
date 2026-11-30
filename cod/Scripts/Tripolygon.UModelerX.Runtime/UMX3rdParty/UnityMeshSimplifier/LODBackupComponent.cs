using UnityEngine;

namespace UMX3rdParty.UnityMeshSimplifier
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
