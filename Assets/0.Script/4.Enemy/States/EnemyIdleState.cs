using UnityEngine;

namespace Enemy
{
    public class EnemyIdleState : EnemyState
    {
        public override bool IsHittable => true;
        public override bool IsParryable => true;

        private float waitTime = 4.0f;
        private float timer = 0f;

        public override void EnterState()
        {
            timer = waitTime;
        }

        public override void UpdateState()
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                enemy.ExecuteNextAction();
            }
        }

        public override void ExitState()
        {
            //Debug.Log("Exiting Idle State");
        }
    }
}