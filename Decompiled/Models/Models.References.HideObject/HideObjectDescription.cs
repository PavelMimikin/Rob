using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.HideObject;

[BinarySerializable]
public class HideObjectDescription : MyEnumItem
{
	public long HideTime { get; }

	public long CheckTime { get; }

	public Vector3 HideOutPosition { get; }

	public Vector3 HideInPosition { get; }

	public HideObjectDescription(string id, int index, long hideTime, long checkTime, Vector3 hideOutPosition, Vector3 hideInPosition)
		: base(null, 0)
	{
	}
}
