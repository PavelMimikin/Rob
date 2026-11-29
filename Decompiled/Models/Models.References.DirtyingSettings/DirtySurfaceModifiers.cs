using References.Attributes;

namespace Models.References.DirtyingSettings;

[BinarySerializable]
public class DirtySurfaceModifiers
{
	public float DirtySpeed { get; }

	public float ClearSpeed { get; }

	public float MinDirtyRange { get; }

	public float MaxDirtyRange { get; }

	public float SpeedToDirty { get; }

	public float SpeedToDirtySqr { get; }

	public DirtySurfaceModifiers(float dirtySpeed, float clearSpeed, float minDirtyRange, float maxDirtyRange, float speedToDirty)
	{
	}
}
