using References.Attributes;

namespace Models.References.Arrest;

[BinarySerializable]
public class ArrestConfig
{
	public long HandcuffTime { get; }

	public long ArrestingTime { get; }

	public long InterruptArrestingTime { get; }

	public long GettingUpTime { get; }

	public long SitTime { get; }

	public long ForceArrestTime { get; }

	public long SitFromKnockoutTime { get; }

	public long ArrestFinishedHideDelay { get; }

	public ArrestConfig(long handcuffTime, long arrestingTime, long interruptArrestingTime, long gettingUpTime, long sitTime, long forceArrestTime, long sitFromKnockoutTime, long arrestFinishedHideDelay)
	{
	}
}
