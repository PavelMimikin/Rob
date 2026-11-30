using LODGroupQuality;
using UnityEngine;

namespace Game.Battle
{
	public class BlobShadowsController : MonoBehaviour
	{
		[SerializeField]
		private Transform _transform;

		[SerializeField]
		private Renderer _renderer;

		[SerializeField]
		[Range(0f, 1f)]
		private float _startAngle;

		[SerializeField]
		[Range(0f, 1f)]
		private float _endAngle;

		[SerializeField]
		private MaterialInstanceProvider _materialInstanceProvider;

		private readonly int _intensityId;

		private Material _currentMaterial;

		private bool _useMaterialInstanceProvider;

		private void Awake()
		{
		}

		private void TakeMaterialInstance(Renderer renderer)
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
