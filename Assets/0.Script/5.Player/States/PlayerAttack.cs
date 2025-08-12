using UnityEngine;
using Enemy;

namespace Player
{
    public class PlayerAttack : MonoBehaviour
    {
        public bool isSkill = false;
        public PlayerFSM _fsm;
        public float power = 0;

        public void Initialize(PlayerFSM fsm)
        {
            _fsm = fsm;
        }

        public void Attack(float power)
        {
            this.power = power;
            _fsm.playerAnimator.PlayAnimation(Enums.ActorAnimationType.Attack);
        }

        public void GiveDamage(LayerMask enemyLayer, float attackRange)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);

            foreach (Collider hitCollider in hitColliders)
            {
                hitCollider.GetComponent<Enemy.Enemy>().TakeDamage(power, false, _fsm.transform.forward);
            }
        }
    }
}