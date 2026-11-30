using UnityEngine.Serialization;

namespace UnityEngine.UI
{
	[RequireComponent(typeof(CanvasRenderer))]
	[AddComponentMenu("UI (Canvas)/Raw Image", 12)]
	public class RawImage : MaskableGraphic
	{
		[FormerlySerializedAs("m_Tex")]
		[SerializeField]
		private Texture m_Texture;

		[SerializeField]
		private Rect m_UVRect;

		public override Texture mainTexture
		{
			get
			{
				return null;
			}
		}

		public Texture texture
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Rect uvRect
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Rect);
			}
			set
			{
			}
		}

		protected RawImage()
		{
		}

		public override void SetNativeSize()
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
		}

		protected override void OnDidApplyAnimationProperties()
		{
		}
	}
}
