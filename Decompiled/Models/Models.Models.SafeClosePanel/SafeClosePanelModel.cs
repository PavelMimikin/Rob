using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References;

namespace Models.Models.SafeClosePanel;

public class SafeClosePanelModel
{
	private readonly IPrimitiveData<bool> _isInProcess;

	private readonly HashSet<int> _initiators;

	public SafeClosePanelDescription Description { get; }

	public bool IsInProcess => false;

	public SafeClosePanelModel(SafeClosePanelData data, SafeClosePanelDescription description)
	{
	}

	public void Start(int initiator)
	{
	}

	public void Interrupt(int initiator)
	{
	}

	public void Finish()
	{
	}

	public void Reset()
	{
	}
}
