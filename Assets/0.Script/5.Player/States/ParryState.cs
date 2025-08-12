using UnityEngine;

namespace Player
{
    public class ParryState : IState
    {
        private PlayerFSM _fsm;
        private float parryTime = 3f;
        private float time = 0;

        public ParryState(PlayerFSM fsm)
        {
            _fsm = fsm;
            _fsm.playerAnimator.PlayAnimation(Enums.ActorAnimationType.Parry);
        }

        public void EnterState()
        {
        }

        public void UpdateState()
        {
            if (time < parryTime)
            {
                time += Time.deltaTime;
            }
            else
            {
                _fsm.ChangeState(new IdleState(_fsm));
            }

            if (_fsm.GetParryInput() == false)
            {
                _fsm.ChangeState(new IdleState(_fsm));
            }
        }

        public void ExitState()
        {
            _fsm.playerAnimator.StopAnimation(Enums.ActorAnimationType.Parry);
        }
    }
}
