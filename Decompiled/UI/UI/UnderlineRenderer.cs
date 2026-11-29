using TMPro;
using UnityEngine;

namespace UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UnderlineRenderer : MonoBehaviour
{
	private struct SpecialCharacter(TMP_Character character)
	{
		public TMP_Character Character = null;

		public TMP_FontAsset FontAsset = null;
	}

	[SerializeField]
	private TMP_FontAsset _font;

	[SerializeField]
	private float _padding;

	[SerializeField]
	private float _thickness;

	private CanvasRenderer _canvasRenderer;

	private SpecialCharacter _underline;

	private Transform _transform;

	private TMP_MeshInfo _meshInfo;

	private Mesh _mesh;

	private Material _underlineMaterial;

	private void Awake()
	{
	}

	public void SetPosition(Vector3 position)
	{
	}

	public void SetMaterial(Material material)
	{
	}

	public void UnsetUnderline()
	{
	}

	private void OnDestroy()
	{
	}

	public void DrawUnderlineMesh(TMP_TextInfo textInfo, int first, int last)
	{
	}

	private Vector2 PackUV(float x, float y, float scale)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset)
	{
	}
}
