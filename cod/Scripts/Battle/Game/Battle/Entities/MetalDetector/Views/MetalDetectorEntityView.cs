using Game.Battle.EntityModel.BattleCharacter.SoundHandling;
using UnityEngine;

namespace Game.Battle.Entities.MetalDetector.Views
{
	public class MetalDetectorEntityView : MonoBehaviour
	{
		[SerializeField]
		private SoundEventView _soundEventView;

		[SerializeField]
		private MeshRenderer[] _bulbsMeshRenderers;

		[SerializeField]
		private Material _successMaterial;

		[SerializeField]
		private Material _failMaterial;

		public void StartSignaling()
		{
		}

		public void StopSignaling()
		{
		}
	}
}
