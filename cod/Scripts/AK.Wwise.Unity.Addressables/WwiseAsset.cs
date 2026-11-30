using UnityEngine;

[PreferBinarySerialization]
public abstract class WwiseAsset : ScriptableObject
{
	[SerializeField]
	[HideInInspector]
	public byte[] RawData;

	[SerializeField]
	[HideInInspector]
	public byte[] hash;

	[SerializeField]
	[HideInInspector]
	public string language;

	public int AssetSize
	{
		get
		{
			return 0;
		}
	}

	public abstract string GetRelativeFilePath();
}
