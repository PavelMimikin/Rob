using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	public class RTHandle
	{
		internal RTHandleSystem m_Owner;

		internal RenderTexture m_RT;

		internal Texture m_ExternalTexture;

		internal RenderTargetIdentifier m_NameID;

		internal bool m_EnableMSAA;

		internal bool m_EnableRandomWrite;

		internal bool m_EnableHWDynamicScale;

		internal bool m_RTHasOwnership;

		internal string m_Name;

		internal bool m_UseCustomHandleScales;

		internal RTHandleProperties m_CustomHandleProperties;

		internal ScaleFunc scaleFunc;

		public Vector2 scaleFactor { get; internal set; }

		public bool useScaling { get; internal set; }

		public Vector2Int referenceSize { get; internal set; }

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				return default(RTHandleProperties);
			}
		}

		public RenderTexture rt
		{
			get
			{
				return null;
			}
		}

		public Texture externalTexture
		{
			get
			{
				return null;
			}
		}

		public RenderTargetIdentifier nameID
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(RenderTargetIdentifier);
			}
		}

		public string name
		{
			get
			{
				return null;
			}
		}

		public bool isMSAAEnabled
		{
			get
			{
				return false;
			}
		}

		public void SetCustomHandleProperties([In][IsReadOnly] ref RTHandleProperties properties)
		{
		}

		public void ClearCustomHandleProperties()
		{
		}

		internal RTHandle(RTHandleSystem owner)
		{
		}

		public static implicit operator RenderTargetIdentifier(RTHandle handle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RenderTargetIdentifier);
		}

		public static implicit operator Texture(RTHandle handle)
		{
			return null;
		}

		public static implicit operator RenderTexture(RTHandle handle)
		{
			return null;
		}

		internal void SetRenderTexture(RenderTexture rt, bool transferOwnership = true)
		{
		}

		internal void SetTexture(Texture tex)
		{
		}

		internal void SetTexture(RenderTargetIdentifier tex)
		{
		}

		public int GetInstanceID()
		{
			return 0;
		}

		public void Release()
		{
		}

		public Vector2Int GetScaledSize(Vector2Int refSize)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public Vector2Int GetScaledSize()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public void SwitchToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = (FastMemoryFlags)1, bool copyContents = false)
		{
		}

		public void CopyToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = (FastMemoryFlags)1)
		{
		}

		public void SwitchOutFastMemory(CommandBuffer cmd, bool copyContents = true)
		{
		}
	}
}
