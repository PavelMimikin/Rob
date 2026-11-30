using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Global.Settings
{
	[IsReadOnly]
	public struct TextureQuality : IEquatable<TextureQuality>
	{
		public readonly int GlobalTextureMipmapLimit;

		public readonly int StreamingMipmapsMemoryBudget;

		public readonly AnisotropicFiltering AnisotropicFiltering;

		public TextureQuality(int globalTextureMipmapLimit, int streamingMipmapsMemoryBudget, AnisotropicFiltering anisotropicFiltering)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			GlobalTextureMipmapLimit = 0;
			StreamingMipmapsMemoryBudget = 0;
			AnisotropicFiltering = (AnisotropicFiltering)0;
		}

		public static TextureQuality From(GraphicsSettingsPreset preset)
		{
			return default(TextureQuality);
		}

		public void Apply()
		{
		}

		public bool Equals(TextureQuality other)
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
	}
}
