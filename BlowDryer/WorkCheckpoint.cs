using System;
using UnityEngine;

namespace BlowDryer
{
	public abstract class WorkCheckpoint<T> : KMonoBehaviour, ISaveLoadable where T : Workable
	{
		private void ClearReactable()
		{
			bool flag = this.reactable != null;
			if (flag)
			{
				this.reactable.Cleanup();
				this.reactable = null;
			}
		}

		private void CreateNewReactable()
		{
			this.reactable = new WorkCheckpoint<T>.WorkCheckpointReactable(this);
		}

		protected abstract bool MustStop(GameObject reactor, float direction);

		protected override void OnCleanUp()
		{
			base.OnCleanUp();
			this.ClearReactable();
		}

		protected override void OnSpawn()
		{
			base.OnSpawn();
			this.workable = base.gameObject.GetComponent<T>();
			this.CreateNewReactable();
		}

		[MyCmpReq]
		protected DirectionControl direction;

		private WorkCheckpoint<T>.WorkCheckpointReactable reactable;

		private T workable;

		private sealed class WorkCheckpointReactable : Reactable
		{
			internal WorkCheckpointReactable(WorkCheckpoint<T> checkpoint) : base(checkpoint.gameObject, "WorkCheckpointReactable", Db.Get().ChoreTypes.Checkpoint, 1, 1, false, 0f, 0f, float.PositiveInfinity)
			{
				if (checkpoint == null)
				{
					throw new ArgumentNullException("checkpoint");
				}
				this.checkpoint = checkpoint;
				this.distractedAnim = Assets.GetAnim("anim_idle_distracted_kanim");
				this.preventChoreInterruption = false;
			}

			protected override void InternalBegin()
			{
				this.reactorNavigator = this.reactor.GetComponent<Navigator>();
				KBatchedAnimController controller = this.reactor.GetComponent<KBatchedAnimController>();
				controller.AddAnimOverrides(this.distractedAnim, 1f);
				controller.Play("idle_pre", KAnim.PlayMode.Once, 1f, 0f);
				controller.Queue("idle_default", KAnim.PlayMode.Loop, 1f, 0f);
				this.checkpoint.CreateNewReactable();
			}

			public override bool InternalCanBegin(GameObject newReactor, Navigator.ActiveTransition transition)
			{
				WorkCheckpoint<T> workCheckpoint = this.checkpoint;
				bool disposed = ((workCheckpoint != null) ? workCheckpoint.workable : default(T)) == null;
				bool flag = disposed;
				if (flag)
				{
					base.Cleanup();
				}
				bool canBegin = !disposed && this.reactor == null;
				bool flag2 = canBegin;
				if (flag2)
				{
					canBegin = this.MustStop(newReactor, (float)transition.x);
				}
				return canBegin;
			}

			protected override void InternalCleanup()
			{
				this.reactorNavigator = null;
			}

			protected override void InternalEnd()
			{
				GameObject reactor = this.reactor;
				if (reactor != null)
				{
					reactor.GetComponent<KBatchedAnimController>().RemoveAnimOverrides(this.distractedAnim);
				}
			}

			private bool MustStop(GameObject dupe, float x)
			{
				WorkableReactable.AllowedDirection dir = this.checkpoint.direction.allowedDirection;
				SuffocationMonitor.Instance suff = (dupe != null) ? dupe.GetSMI<SuffocationMonitor.Instance>() : null;
				return (dir == WorkableReactable.AllowedDirection.Any || dir == WorkableReactable.AllowedDirection.Left == x < 0f) && this.checkpoint.workable.GetWorker() != null && this.checkpoint.MustStop(dupe, x) && (suff == null || !suff.IsSuffocating());
			}

			public override void Update(float dt)
			{
				WorkCheckpoint<T> workCheckpoint = this.checkpoint;
				bool flag = ((workCheckpoint != null) ? workCheckpoint.workable : default(T)) == null || this.reactorNavigator == null;
				if (flag)
				{
					base.Cleanup();
				}
				else
				{
					this.reactorNavigator.AdvancePath(false);
					bool flag2 = !this.reactorNavigator.path.IsValid() || !this.MustStop(this.reactor, (float)this.reactorNavigator.GetNextTransition().x);
					if (flag2)
					{
						base.Cleanup();
					}
				}
			}

			private readonly WorkCheckpoint<T> checkpoint;

			private readonly KAnimFile distractedAnim;

			private Navigator reactorNavigator;
		}
	}
}
