using UI;
using UnityEngine;

namespace Game.Locations
{
	public class ClanBorderInfoView : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer _meshRenderer;

		[field: SerializeField]
		public TextLabel<string> ClanName { get; private set; }

		public void SetEmblem(Material material)
		{
		}
	}
}
