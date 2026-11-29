using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class RiggingBoneTree
{
	[Serializable]
	public class RiggingBone : INotifyPropertyChanged
	{
		[SerializeField]
		private bool isSelected;

		public Matrix4x4 matrix;

		public Transform transform;

		public int parentIndex;

		public List<int> childrenIndex;

		public int depth;

		[CompilerGenerated]
		private PropertyChangedEventHandler m_PropertyChanged;

		public string name => null;

		public Vector3 pos
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
			set
			{
			}
		}

		public Quaternion rotation
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default;
			}
			set
			{
			}
		}

		public bool IsSelected
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsTop => false;

		public event PropertyChangedEventHandler PropertyChanged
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

		public RiggingBone GetParent(List<RiggingBone> riggingBones)
		{
			return null;
		}

		public RiggingBone GetChildren(List<RiggingBone> riggingBones, int childIndex)
		{
			return null;
		}

		public RiggingBone(Transform inTransform)
		{
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static bool operator ==(RiggingBone lhs, RiggingBone rhs)
		{
			return false;
		}

		public static bool operator !=(RiggingBone lhs, RiggingBone rhs)
		{
			return false;
		}

		public bool IsRoot(List<RiggingBone> riggingBones)
		{
			return false;
		}

		public Vector3 GetStart(List<RiggingBone> riggingBones)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public Vector3 GetEnd()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public Vector3 GetEnd(RiggingBone prevBone)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}

		public float GetSize(List<RiggingBone> riggingBones, float defaultSize)
		{
			return 0f;
		}

		private float GetSizeInternal(List<RiggingBone> riggingBones, float defaultSize, int depth)
		{
			return 0f;
		}

		public PathData GetPathData(List<RiggingBone> riggingBones)
		{
			return default;
		}
	}

	[SerializeField]
	private List<RiggingBone> riggingBones;

	[SerializeField]
	private RiggingBone rootRiggingBone;

	[SerializeField]
	private RiggingBone[] selectedBones;

	[CompilerGenerated]
	private EventHandler m_TreeChanged;

	[CompilerGenerated]
	private EventHandler m_SelectionChanged;

	public List<RiggingBone> RiggingBones => null;

	public RiggingBone RootRiggingBone => null;

	public RiggingBone[] SelectedBones
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event EventHandler TreeChanged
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

	public event EventHandler SelectionChanged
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

	public void Clear()
	{
	}

	public bool IsValidate()
	{
		return false;
	}

	private static void Backup(List<RiggingBone> riggingBones, RiggingBone riggingBone, RiggingBoneBackup riggingBoneBackup)
	{
	}

	public void Backup(ref RiggingBoneBackup rootRiggingBoneBackup, ref List<RiggingBoneBackup> riggingBoneBackupList)
	{
	}

	private static void Restore(RiggingBone riggingBone, RiggingBoneBackup riggingBoneBackup)
	{
	}

	public void Restore(RiggingBoneBackup rootRiggingBoneBackup, List<RiggingBoneBackup> riggingBoneBackupList)
	{
	}

	public void BuildBoneTree(Transform rootBone)
	{
	}

	public void Copy(Transform rootBone, RiggingBoneTree sourceBoneTree)
	{
	}

	private RiggingBone BuildBones(Transform searchTransform, int inDepth)
	{
		return null;
	}

	public RiggingBone SearchBone(Transform searchTransform)
	{
		return null;
	}

	public RiggingBone SearchBone(string boneName)
	{
		return null;
	}

	private void RiggingBone_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}
}
