using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Enemy
{
    public class Enemy : MonoBehaviour
    {
        public string enemyName = "GodMan";
        public EnemyStats Stats { get; private set; }
        private int currentHealth;

        public Rigidbody enemyRigidbody;

        public List<StateClassData> ActStateList;
        public List<StateClassData> VfxStateList;

        private Queue<EnemyState> actionQueue = new Queue<EnemyState>();
        public EnemyState currentState;
        private const int maxActionCount = 5;

        private Transform player;

        public ActorAnimator enemyAnimator;

        public bool isParring;

        void Start()
        {
            Stats = DataManager.Instance.GetEnemyStats(enemyName);
            if (Stats != null)
            {
                currentHealth = Stats.maxHealth;
            }

            for (int i = 0; i < ActStateList.Count; i++)
            {
                ActStateList[i].StateScript.Initialize(this);
            }
            for (int i = 0; i < VfxStateList.Count; i++)
            {
                VfxStateList[i].StateScript.Initialize(this);
            }
            /*
            ActStateList.Select(s => s.StateScript)
                .Concat(VfxStateList.Select(s => s.StateScript))
                .ToList()
                .ForEach(s => s.Initialize(this)); */ //링큐로 가능

            // 초기 행동 큐 채우고 첫 상태 실행
            FillActionQueue();
            ExecuteNextAction();
        }

        void Update()
        {
            if (currentState != null)
            {
                currentState.UpdateState();
            }
        }

        public void FillActionQueue()
        {
            ClearActionQueue();
            for (int i = 0; i < maxActionCount; i++)
            {
                actionQueue.Enqueue(ActStateList[Random.Range(0, ActStateList.Count)].StateScript);
            }
        }

        public void ExecuteNextAction()
        {
            if (actionQueue.Count > 0)
            {
                EnemyState nextAction = actionQueue.Dequeue();
                TransitionToState(nextAction);
            }
            else
            {
                FillActionQueue();
                ExecuteNextAction();
            }
        }

        public void TransitionToState(EnemyState newState)
        {
            if (currentState != null)
            {
                currentState.ExitState();
            }

            currentState = newState;
            currentState.EnterState();
        }

        public void TakeDamage(float damage, bool isSkillAttack, Vector3 hitDirection)
        {
            if (!currentState.IsHittable) return;
            Debug.Log("공격당함");

            bool parried = false;

            if (!isSkillAttack && currentState.IsParryable)
            {
                float parryChance = GetParryChance(hitDirection);
                if (Random.Range(0f, 100f) < parryChance)
                {
                    isParring = true;
                    ClearActionQueue();
                    TransitionToState(VfxStateList.FirstOrDefault(s => s.StateType == StateType.Damaged).StateScript);
                }
            }

            if (!parried)
            {
                isParring = false;
                int actualDamage = Mathf.Max(1, (int)damage - Stats.defense);
                currentHealth -= actualDamage;

                ClearActionQueue();
                TransitionToState(VfxStateList.FirstOrDefault(s => s.StateType == StateType.Damaged).StateScript);

                if (currentHealth <= 0)
                {
                    Die();
                }
            }
        }

        private float GetParryChance(Vector3 hitDirection)
        {
            Vector3 enemyForward = transform.forward;
            float dotProduct = Vector3.Dot(enemyForward.normalized, hitDirection.normalized);

            if (dotProduct > 0.5f)
            {
                return Random.Range(20f, 100f);
            }
            else
            {
                return Random.Range(0f, 50f);
            }
        }

        public void ClearActionQueue()
        {
            actionQueue.Clear();
        }

        private void Die()
        {
            Destroy(gameObject);
        }
    }

    [System.Serializable]
    public class StateClassData
    {
        public StateType StateType;
        public EnemyState StateScript;
    }

    [System.Serializable]
    public enum StateType
    {
        Idle,
        Attack,
        Patrol,
        Wait,
        Parry,
        Damaged
    }
}