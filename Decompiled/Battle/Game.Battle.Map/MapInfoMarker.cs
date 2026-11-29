using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Battle.Map;

public record MapInfoMarker(IMapMarkerModel MarkerModel) : MapPoint(default, Dimension.Vector2)
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public IMapMarkerModel MarkerModel { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(MapInfoMarker? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected MapInfoMarker(MapInfoMarker original)
		: base(default, Dimension.Vector2)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}

	[CompilerGenerated]
	public void Deconstruct(out IMapMarkerModel MarkerModel)
	{
		MarkerModel = null;
	}
}
