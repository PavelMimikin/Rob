using UnityEngine;
using UnityEngine.UI;

namespace UI;

[ExecuteAlways]
public class ImageExtend : Image
{
	public enum Options
	{
		None,
		NativeSize,
		NativeSizeShrinkToParent
	}

	public Options SizeOptions;

	private bool? _enabled;

	public bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override void OnEnable()
	{
	}

	private void ResolveSize()
	{
	}

	private void SetNativeSizeShrinkToParent()
	{
	}

	public void SetSprite(Sprite value)
	{
	}
}
