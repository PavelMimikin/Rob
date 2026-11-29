using System;

[Serializable]
public struct WwiseStructureChangeChange
{
	public string type;

	public WwiseStructureChangeNameChange nameChange;

	public WwiseStructureChangeParentChange parentChange;
}
