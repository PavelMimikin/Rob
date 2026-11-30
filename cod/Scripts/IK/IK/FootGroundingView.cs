using UnityEngine;

namespace IK
{
	[ExecuteAlways]
	public class FootGroundingView : MonoBehaviour
	{
		[SerializeField]
		private LimbIKView _leftLeg;

		[SerializeField]
		private LimbIKView _rightLeg;

		[SerializeField]
		private Transform _leftFoot;

		[SerializeField]
		private Transform _rightFoot;

		[SerializeField]
		private Transform _pelvis;

		[SerializeField]
		private string _groundNamePrefix;

		[SerializeField]
		private string _groundNameSuffix;

		[SerializeField]
		private float _rayUp;

		[SerializeField]
		private float _rayDown;

		[SerializeField]
		private float _maxSlope;

		[Range(0f, 1f)]
		[SerializeField]
		private float _weight;

		[Tooltip("Применять IK в превью таймлайна. Выключается после запекания, иначе коррекция наложится дважды.")]
		[SerializeField]
		private bool _livePreview;

		public LimbIKView LeftLeg
		{
			get
			{
				return null;
			}
		}

		public LimbIKView RightLeg
		{
			get
			{
				return null;
			}
		}

		public Transform Pelvis
		{
			get
			{
				return null;
			}
		}

		public bool LivePreview
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
