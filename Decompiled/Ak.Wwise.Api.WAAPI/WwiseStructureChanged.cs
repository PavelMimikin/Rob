using System;
using System.Collections.Generic;

[Serializable]
public struct WwiseStructureChanged
{
	public WwiseObjectInfoJsonObject @object;

	public List<WwiseStructureChangeChange> changes;

	private void ParseInfo()
	{
	}
}
