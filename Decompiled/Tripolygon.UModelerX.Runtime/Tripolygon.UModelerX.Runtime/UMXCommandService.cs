using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.UI;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

public static class UMXCommandService
{
	public class ExecutionScope : IDisposable
	{
		public void Dispose()
		{
		}
	}

	private static int counter;

	private static readonly Dictionary<string, UMXCommandObject> CommandObjectByName;

	private static readonly UMXCommandCollection CommandList;

	private static UMXCommandTransaction transaction;

	private static UMXCommandObject transactionObject;

	private static string[] oldUndoItems;

	private static string[] oldRedoItems;

	public static Action<string> commandExceptions;

	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> m_Undone;

	[CompilerGenerated]
	private static EventHandler<UMXCommandExecutedEventArgs> m_Executed;

	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> m_TransactionBegun;

	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> m_TransactionEnded;

	[CompilerGenerated]
	private static EventHandler<UMXCommandEventArgs> m_TransactionCancelled;

	[CompilerGenerated]
	private static EventHandler<UMXCommandInitializedEventArgs> m_Initialized;

	[CompilerGenerated]
	private static EventHandler<UMXCommandReleasedEventArgs> m_Released;

	public static string[] OldUndoItems => null;

	public static string[] OldRedoItems => null;

	public static UMXCommandCollection Commands => null;

	public static bool IsUndoing { get; internal set; }

	public static bool IsRedoing { get; private set; }

	public static bool IsExecuting { get; private set; }

	public static bool IsInitialized { get; private set; }

	public static bool IsTransactional => false;

	internal static Application Application { get; set; }

	public static event EventHandler<UMXCommandEventArgs> Undone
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

	public static event EventHandler<UMXCommandExecutedEventArgs> Executed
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

	public static event EventHandler<UMXCommandEventArgs> TransactionBegun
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

	public static event EventHandler<UMXCommandEventArgs> TransactionEnded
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

	public static event EventHandler<UMXCommandEventArgs> TransactionCancelled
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

	public static event EventHandler<UMXCommandInitializedEventArgs> Initialized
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

	public static event EventHandler<UMXCommandReleasedEventArgs> Released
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

	public static object GetObject(ICommand command)
	{
		return null;
	}

	public static ICommand GetCommand(object obj)
	{
		return null;
	}

	internal static List<UMXCommandObject> FindCommands(Predicate<ICommand> predicate)
	{
		return null;
	}

	internal static void ClearObject(UMXCommandObject commandObject)
	{
	}

	public static void Execute(ICommand command)
	{
	}

	public static ICommandTransaction BeginTransaction(string transactionName)
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Initialize(Application application, string[] undoItems, string[] redoItems)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Release(bool backup)
	{
	}

	internal static void UpdateCommand(string[] undoItems, string[] redoItems)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Update()
	{
	}

	internal static void CommitTransaction(UMXCommandTransaction transaction)
	{
	}

	internal static void RollbackTransaction(UMXCommandTransaction transaction)
	{
	}

	internal static void InvokeUndoneEvent(object commandObject, string commandName)
	{
	}

	internal static void InvokeExecutedEvent(object commandObject, string commandName, bool isRedoing)
	{
	}

	private static UMXCommandObject CreateCommandObject(ICommand command)
	{
		return null;
	}

	private static object CreateCommandItem(int index, string item)
	{
		return null;
	}

	private static void DisposeCommandItem(object obj)
	{
	}

	private static GameObject GetGruopCommandActiveObject(UMXCommandGroup commandGroups)
	{
		return null;
	}

	private static GameObject GetCommandActiveObject(UMXCommandObject commandObject)
	{
		return null;
	}

	private static void Sync()
	{
	}
}
