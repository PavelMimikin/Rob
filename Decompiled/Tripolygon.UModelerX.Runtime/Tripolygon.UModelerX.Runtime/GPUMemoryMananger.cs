using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public class GPUMemoryMananger
{
	public interface GPUMemoryInformation
	{
		bool Compare(GPUMemoryInformation compare);
	}

	public class RenderTextureContainer : GPUMemoryContainer
	{
		public struct RenderTextureInfomation : GPUMemoryInformation
		{
			public int widthPixel = 0;

			public int heightPixel = 0;

			public int depth = 0;

			public RenderTextureFormat textureFormat = (RenderTextureFormat)0;

			public RenderTextureReadWrite readWrite = (RenderTextureReadWrite)0;

			public bool Compare(GPUMemoryInformation compare)
			{
				return false;
			}

			public RenderTextureInfomation(int widthPixel, int heightPixel)
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			}

			public RenderTextureInfomation(int widthPixel, int heightPixel, int depth)
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			}

			public RenderTextureInfomation(int widthPixel, int heightPixel, int depth, RenderTextureFormat textureFormat, RenderTextureReadWrite readWrite)
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			}
		}

		private RenderTexture renderTexture;

		public RenderTextureInfomation renderTextureInfomation;

		public RenderTexture RenderTexture => null;

		public int width => 0;

		public int height => 0;

		public override bool IsValid => false;

		public static implicit operator RenderTexture(RenderTextureContainer d)
		{
			return null;
		}

		public override void CreateContainer(GPUMemoryInformation memoryInfomation)
		{
		}

		public override bool Compare(GPUMemoryInformation compare)
		{
			return false;
		}

		public override void OnRelase()
		{
		}

		public override void Dispose()
		{
		}
	}

	public class Texture2DContainer : GPUMemoryContainer
	{
		public struct Texture2DInformation : GPUMemoryInformation
		{
			public int widthPixel = 0;

			public int heightPixel = 0;

			public TextureFormat textureFormat = (TextureFormat)0;

			public int mipCount = 0;

			public bool linear = false;

			public static byte[] pngHeader;

			public static byte[] pngIHDR;

			public bool Compare(GPUMemoryInformation compare)
			{
				return false;
			}

			public Texture2DInformation(int widthPixel, int heightPixel)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			}

			public Texture2DInformation(int widthPixel, int heightPixel, TextureFormat textureFormat, bool mipChain, bool linear)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			}

			public Texture2DInformation(int widthPixel, int heightPixel, TextureFormat textureFormat, int mipCount, bool linear)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			}

			public Texture2DInformation(byte[] pngData)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			}
		}

		private Texture2D texture2D;

		public Texture2DInformation texture2DInformation;

		public Texture2D Texture2D => null;

		public int width => 0;

		public int height => 0;

		public override bool IsValid => false;

		public FilterMode filterMode
		{
			get
			{
				return (FilterMode)0;
			}
			set
			{
			}
		}

		public static implicit operator Texture2D(Texture2DContainer d)
		{
			return null;
		}

		public override void CreateContainer(GPUMemoryInformation memoryInfomation)
		{
		}

		public override bool Compare(GPUMemoryInformation compare)
		{
			return false;
		}

		public override void Dispose()
		{
		}

		public void UpdateInfomation()
		{
		}

		public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps = true)
		{
		}

		public void SetPixels32(Color32[] colors, int miplevel = 0)
		{
		}

		public void Apply()
		{
		}

		public void LoadImage(byte[] data)
		{
		}

		public byte[] EncodeToPNG()
		{
			return null;
		}

		public Color[] GetPixels()
		{
			return null;
		}

		internal Color GetPixel(int v1, int v2)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public abstract class GPUMemoryContainer
	{
		public float lastAccessTime;

		public bool isCapture;

		public bool releaseOnCollect;

		public virtual bool IsCapture
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public abstract bool IsValid { get; }

		public virtual void CreateContainer(GPUMemoryInformation memoryInfomation)
		{
		}

		~GPUMemoryContainer()
		{
		}

		public abstract bool Compare(GPUMemoryInformation compare);

		public abstract void Dispose();

		public virtual void OnCapture()
		{
		}

		public virtual void OnRelase()
		{
		}
	}

	public const float RemoveTime = 10f;

	private static GPUMemoryMananger mananger;

	private List<GPUMemoryContainer> containers;

	public static GPUMemoryMananger GetMananger()
	{
		return null;
	}

	public static T GetMemory<T>(GPUMemoryInformation getProfile) where T : GPUMemoryContainer, new()
	{
		return null;
	}

	public static void ReleaseMemory(GPUMemoryContainer releaseContainer)
	{
	}

	~GPUMemoryMananger()
	{
	}

	private void Clear()
	{
	}

	private void RemoveUnusedMemory()
	{
	}

	private T Get<T>(GPUMemoryInformation getProfile) where T : GPUMemoryContainer, new()
	{
		return null;
	}

	private void Release(GPUMemoryContainer releaseContainer)
	{
	}
}
