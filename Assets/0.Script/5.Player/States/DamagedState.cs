using Unity.Mathematics;
using UnityEngine;

namespace Player
{
    public class DamagedState : IState
    {
        private PlayerFSM _fsm;
        private float pushBackForce;
        private float pushBackDuration;
        private float elapsedTime;
        private bool isParry;
        private Transform other;

        public DamagedState(PlayerFSM fsm, bool isParry = false, Transform other = null)
        {
            _fsm = fsm;
            _fsm.playerAnimator.FootEffectOn();
            this.isParry = isParry;
            if (other != null)
            {
                this.other = other;
            }

            if (isParry == true)
            {
                SoundManager.Instance.PlaySound(Enums.Sfx.SwordAttackParry);
                this.pushBackForce = 10f;
                this.pushBackDuration = 0.8f;
                _fsm.playerAnimator.PlayAnimation(Enums.ActorAnimationType.BounceParry);
            }
            else
            {
                SoundManager.Instance.PlaySound(Enums.Sfx.SwordAttackNotParry);
                this.pushBackForce = 29f;
                this.pushBackDuration = 2f;
                _fsm.playerAnimator.PlayAnimation(Enums.ActorAnimationType.Bounce);
            }
        }

        public void EnterState()
        {
            Vector3 pushDirection = -_fsm.transform.forward;
            if (other != null)
            {
                pushDirection = other.transform.forward;
                Quaternion targetRotation = Quaternion.LookRotation(-pushDirection);
                _fsm.transform.rotation = quaternion.Euler(_fsm.transform.rotation.x, targetRotation.y, _fsm.transform.rotation.z);
            }
            _fsm.playerRigidbody.AddForce(pushDirection * pushBackForce, ForceMode.Impulse);
            elapsedTime = 0f;

            _fsm.playerAnimator.PlayAnimation(Enums.ActorAnimationType.Bounce);
        }

        public void UpdateState()
        {
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= pushBackDuration)
            {
                _fsm.playerRigidbody.linearVelocity = Vector3.zero;
                _fsm.ChangeState(new IdleState(_fsm));
            }
        }

        public void ExitState()
        {
            _fsm.playerAnimator.FootEffectOff();
            _fsm.playerAnimator.StopAnimation(Enums.ActorAnimationType.BounceParry);
            _fsm.playerAnimator.StopAnimation(Enums.ActorAnimationType.Bounce);
        }
    }
}