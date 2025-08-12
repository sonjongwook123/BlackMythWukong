using System.Collections;
using UnityEngine;

namespace Enemy
{
    public class GodEnemyAttackState : EnemyState
    {
        public override bool IsHittable => false; // 공격 중에는 피격 불가
        public override bool IsParryable => false; // 공격 중에는 패링 불가

        public float attackTime = 2.5f;
        private float timer = 0f;

        public float parabolaHeight = 12.0f;   // 포물선 정점의 높이
        public float attackDistance = 2.0f;   // 플레이어 앞에서 멈출 거리

        public Transform playerTransform;
        public Vector3 targetPosition;
        public float detectionRadius = 10f;

        public override void EnterState()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            playerTransform = player.transform;
            targetPosition = playerTransform.position - Vector3.forward.normalized * attackDistance;

            timer = attackTime;
            StartCoroutine(MoveInParabola(targetPosition));
        }

        public override void UpdateState()
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                // 공격 종료 후 다음 행동 실행
                //enemy.ExecuteNextAction();
            }
        }

        private IEnumerator MoveInParabola(Vector3 targetPosition)
        {
            if (animator != null)
            {
                //animator.SetTrigger("Attack");
                enemy.enemyAnimator.PlayAnimation(Enums.ActorAnimationType.Attack);
                SoundManager.Instance.PlaySound(Enums.Sfx.JumpRock);
            }
            else
            {
                Debug.LogWarning("Animator not assigned!");
            }

            Vector3 startPosition = transform.position;
            float elapsedTime = 0f;

            Vector3 lookDirection = (playerTransform.position - transform.position).normalized;
            lookDirection.y = 0;
            transform.rotation = Quaternion.LookRotation(lookDirection);

            while (elapsedTime < attackTime)
            {
                float t = elapsedTime / attackTime;
                float yOffset = parabolaHeight * 4 * (t - t * t);

                transform.position = Vector3.Lerp(startPosition, targetPosition, t) + new Vector3(0, yOffset, 0);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPosition;
            AttackPlayer();
        }

        public void AttackPlayer()
        {
            if (Vector3.Distance(transform.position, playerTransform.position) < detectionRadius)
            {
                playerTransform.GetComponent<IDamageable>().TakeDamage(10, transform);
            }
            enemy.ExecuteNextAction();
        }

        public override void ExitState()
        {
            enemy.enemyAnimator.StopAnimation(Enums.ActorAnimationType.Attack);
        }
    }
}