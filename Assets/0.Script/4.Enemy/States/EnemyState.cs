using UnityEngine;

namespace Enemy
{
    public abstract class EnemyState : MonoBehaviour
    {
        protected Enemy enemy;
        protected Animator animator;

        public void Initialize(Enemy enemy)
        {
            this.enemy = enemy;
            if (animator == null)
            {
                animator = this.enemy.GetComponent<Animator>();
            }
        }

        public abstract void EnterState();
        public abstract void UpdateState();
        public abstract void ExitState();

        public abstract bool IsHittable { get; }
        public abstract bool IsParryable { get; }
    }
}