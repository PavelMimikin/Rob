using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.UI.Input;

public class RelayAction : IAction
{
	private readonly Func<object, bool> canInvoke;

	private readonly Action<object> invoke;

	private string name;

	[CompilerGenerated]
	private EventHandler m_CanInvokeChanged;

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event EventHandler CanInvokeChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public RelayAction(Action<object> invoke)
	{
	}

	public RelayAction(Action<object> invoke, Func<object, bool> canInvoke)
	{
	}

	public RelayAction(Action invoke, Func<bool> canInvoke)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public void InvokeCanInvokeChanged()
	{
	}

	bool IAction.CanInvoke(object parameter)
	{
		return false;
	}

	void IAction.Invoke(object parameter)
	{
	}
}
