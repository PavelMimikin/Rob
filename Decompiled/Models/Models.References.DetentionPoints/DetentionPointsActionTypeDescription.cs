using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DetentionPoints;

[BinarySerializable]
public class DetentionPointsActionTypeDescription : MyEnumItem
{
	public int DetentionPoints { get; }

	public DetentionPointsActionTypeDescription(string id, int index, int detentionPoints)
		: base(null, 0)
	{
	}
}
