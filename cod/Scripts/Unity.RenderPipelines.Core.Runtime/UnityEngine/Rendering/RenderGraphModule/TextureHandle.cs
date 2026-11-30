using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[IsReadOnly]
	[DebuggerDisplay("Texture ({handle.index})")]
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	public struct TextureHandle : IEquatable<TextureHandle>
	{
		private static TextureHandle s_NullHandle;

		internal readonly ResourceHandle handle;

		private readonly bool builtin;

		public static TextureHandle nullHandle
		{
			get
			{
				return default(TextureHandle);
			}
		}

		internal TextureHandle([In][IsReadOnly] ref ResourceHandle h)
		{
			handle = default(ResourceHandle);
			builtin = false;
		}

		internal TextureHandle(int handle, bool shared = false, bool builtin = false)
		{
			this.handle = default(ResourceHandle);
			this.builtin = false;
		}

		public static implicit operator RenderTargetIdentifier(TextureHandle texture)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(RenderTargetIdentifier);
		}

		public static implicit operator Texture(TextureHandle texture)
		{
			return null;
		}

		public static implicit operator RenderTexture(TextureHandle texture)
		{
			return null;
		}

		public static implicit operator RTHandle(TextureHandle texture)
		{
			return null;
		}

		public bool Equals(TextureHandle other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(TextureHandle lhs, TextureHandle rhs)
		{
			return false;
		}

		public static bool operator !=(TextureHandle lhs, TextureHandle rhs)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsValid()
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal bool IsBuiltin()
		{
			return false;
		}

		public TextureDesc GetDescriptor(RenderGraph renderGraph)
		{
			return default(TextureDesc);
		}
	}
}
