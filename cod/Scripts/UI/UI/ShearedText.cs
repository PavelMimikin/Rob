using TMPro;
using UnityEngine;

namespace UI
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(TMP_Text))]
	public class ShearedText : MonoBehaviour
	{
		[Range(-30f, 30f)]
		[SerializeField]
		private float _perLineOffset;

		private TMP_Text _cachedLabel;

		private TMP_MeshInfo[] _copy;

		private bool _isInited;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void ShearText(TMP_TextInfo textInfo)
		{
		}

		private void OnValidate()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
