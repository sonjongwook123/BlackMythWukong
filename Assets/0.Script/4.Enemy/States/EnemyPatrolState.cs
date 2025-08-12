using UnityEngine;
using System.Collections;

namespace Enemy
{
    public class EnemyPatrolState : EnemyState
    {
        public override bool IsHittable => true;
        public override bool IsParryable => true;

        private Vector3[] patrolPoints;
        private int currentPointIndex = 0;

        public override void EnterState()
        {
            patrolPoints = new Vector3[]
                { new Vector3(5, 0, 5),
                new Vector3(-5, 0, 5),
                new Vector3(-5, 0, -5),
                new Vector3(5, 0, -5) };
        }

        public override void UpdateState()
        {
            Vector3 targetPoint = patrolPoints[currentPointIndex];
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, targetPoint,
                enemy.Stats.moveSpeed * Time.deltaTime);

            if (Vector3.Distance(enemy.transform.position, targetPoint) < 0.1f)
            {
                currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
                enemy.ExecuteNextAction();
            }
        }

        public override void ExitState()
        {
        }
    }
}