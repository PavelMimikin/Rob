using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	public class Texture2DAtlas
	{
		private enum BlitType
		{
			Default = 0,
			CubeTo2DOctahedral = 1,
			SingleChannel = 2,
			CubeTo2DOctahedralSingleChannel = 3
		}

		protected const int kGPUTexInvalid = 0;

		protected const int kGPUTexValidMip0 = 1;

		protected const int kGPUTexValidMipAll = 2;

		protected RTHandle m_AtlasTexture;

		protected int m_Width;

		protected int m_Height;

		protected GraphicsFormat m_Format;

		protected bool m_UseMipMaps;

		private bool m_IsAtlasTextureOwner;

		private AtlasAllocator m_AtlasAllocator;

		[TupleElementNames(new string[] { "scaleOffset", "size" })]
		private Dictionary<int, ValueTuple<Vector4, Vector2Int>> m_AllocationCache;

		private Dictionary<int, int> m_IsGPUTextureUpToDate;

		private Dictionary<int, int> m_TextureHashes;

		private static readonly Vector4 fullScaleOffset;

		private static readonly int s_MaxMipLevelPadding;

		public static int maxMipLevelPadding
		{
			get
			{
				return 0;
			}
		}

		public RTHandle AtlasTexture
		{
			get
			{
				return null;
			}
		}

		public Texture2DAtlas(int width, int height, GraphicsFormat format, FilterMode filterMode = (FilterMode)0, bool powerOfTwoPadding = false, string name = "", bool useMipMap = true)
		{
		}

		public void Release()
		{
		}

		public void ResetAllocator()
		{
		}

		public void ClearTarget(CommandBuffer cmd)
		{
		}

		protected int GetTextureMipmapCount(int width, int height)
		{
			return 0;
		}

		protected bool Is2D(Texture texture)
		{
			return false;
		}

		protected bool IsSingleChannelBlit(Texture source, Texture destination)
		{
			return false;
		}

		private void Blit2DTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips, BlitType blitType)
		{
		}

		protected void MarkGPUTextureValid(int instanceId, bool mipAreValid = false)
		{
		}

		protected void MarkGPUTextureInvalid(int instanceId)
		{
		}

		public virtual void BlitTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
		}

		public virtual void BlitOctahedralTexture(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, Vector4 sourceScaleOffset, bool blitMips = true, int overrideInstanceID = -1)
		{
		}

		public virtual void BlitCubeTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, bool blitMips = true, int overrideInstanceID = -1)
		{
		}

		public virtual bool AllocateTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture, int width, int height, int overrideInstanceID = -1)
		{
			return false;
		}

		public bool AllocateTextureWithoutBlit(Texture texture, int width, int height, ref Vector4 scaleOffset)
		{
			return false;
		}

		public virtual bool AllocateTextureWithoutBlit(int instanceId, int width, int height, ref Vector4 scaleOffset)
		{
			return false;
		}

		protected int GetTextureHash(Texture textureA, Texture textureB)
		{
			return 0;
		}

		public int GetTextureID(Texture texture)
		{
			return 0;
		}

		public int GetTextureID(Texture textureA, Texture textureB)
		{
			return 0;
		}

		public bool IsCached(out Vector4 scaleOffset, Texture textureA, Texture textureB)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			scaleOffset = default(Vector4);
			return false;
		}

		public bool IsCached(out Vector4 scaleOffset, Texture texture)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			scaleOffset = default(Vector4);
			return false;
		}

		public bool IsCached(out Vector4 scaleOffset, int id)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			scaleOffset = default(Vector4);
			return false;
		}

		internal Vector2Int GetCachedTextureSize(int id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public virtual bool NeedsUpdate(Texture texture, bool needMips = false)
		{
			return false;
		}

		public virtual bool NeedsUpdate(int id, int updateCount, bool needMips = false)
		{
			return false;
		}

		public virtual bool NeedsUpdate(Texture textureA, Texture textureB, bool needMips = false)
		{
			return false;
		}

		public virtual bool AddTexture(CommandBuffer cmd, ref Vector4 scaleOffset, Texture texture)
		{
			return false;
		}

		public virtual bool UpdateTexture(CommandBuffer cmd, Texture oldTexture, Texture newTexture, ref Vector4 scaleOffset, Vector4 sourceScaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			return false;
		}

		public virtual bool UpdateTexture(CommandBuffer cmd, Texture texture, ref Vector4 scaleOffset, bool updateIfNeeded = true, bool blitMips = true)
		{
			return false;
		}

		internal bool EnsureTextureSlot(out bool isUploadNeeded, ref Vector4 scaleBias, int key, int width, int height)
		{
			isUploadNeeded = default(bool);
			return false;
		}
	}
}
