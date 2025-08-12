using UnityEngine;

namespace Enemy
{
    public class EnemyDamagedState : EnemyState
    {
        public override bool IsHittable => false;
        public override bool IsParryable => false;

        private float pushBackForce;
        private float pushBackDuration = 3f;
        private float timer = 0f;

        public override void EnterState()
        {
            Vector3 pushDirection = -enemy.transform.forward;

            if (enemy.isParring == true)
            {
                SoundManager.Instance.PlaySound(Enums.Sfx.SwordAttackParry);
                enemy.enemyAnimator.PlayAnimation(Enums.ActorAnimationType.BounceParry);
                enemy.enemyRigidbody.AddForce(pushDirection * 6, ForceMode.Impulse);
            }
            else
            {
                SoundManager.Instance.PlaySound(Enums.Sfx.SwordAttackNotParry);
                enemy.enemyAnimator.PlayAnimation(Enums.ActorAnimationType.Bounce);
                enemy.enemyRigidbody.AddForce(pushDirection * 16, ForceMode.Impulse);
            }
            timer = pushBackDuration;
        }

        public override void UpdateState()
        {
            timer += Time.deltaTime;
            if (timer >= pushBackDuration)
            {
                enemy.enemyRigidbody.linearVelocity = Vector3.zero;
                enemy.FillActionQueue();
                enemy.ExecuteNextAction();
            }
        }

        public override void ExitState()
        {
            enemy.enemyAnimator.StopAnimation(Enums.ActorAnimationType.Bounce);
            enemy.enemyAnimator.StopAnimation(Enums.ActorAnimationType.BounceParry);
        }
    }
}