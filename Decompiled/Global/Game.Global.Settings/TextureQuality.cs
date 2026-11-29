using System;
using UnityEngine;

namespace Game.Global.Settings;

public readonly struct TextureQuality(int globalTextureMipmapLimit, int streamingMipmapsMemoryBudget, AnisotropicFiltering anisotropicFiltering) : IEquatable<TextureQuality>
{
	public readonly int GlobalTextureMipmapLimit = 0;

	public readonly int StreamingMipmapsMemoryBudget = 0;

	public readonly AnisotropicFiltering AnisotropicFiltering = (AnisotropicFiltering)0;

	public static TextureQuality From(GraphicsSettingsPreset preset)
	{
		return default;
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
