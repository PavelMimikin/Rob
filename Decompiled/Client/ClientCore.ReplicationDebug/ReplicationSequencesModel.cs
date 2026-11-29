using System.Collections.Generic;

namespace ClientCore.ReplicationDebug;

public class ReplicationSequencesModel
{
	private readonly Dictionary<string, List<int>> _sequences;

	public int TagsCount => 0;

	public IEnumerable<string> Tags => null;

	public void Add(string tag, int value)
	{
	}

	public int GetTagSequenceLength(string tag)
	{
		return 0;
	}

	public IEnumerable<int> GetSequence(string tag)
	{
		return null;
	}

	public void Clear()
	{
	}
}
