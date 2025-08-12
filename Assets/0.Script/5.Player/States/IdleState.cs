using UnityEngine;

namespace Player
{
    public class IdleState : IState
    {
        private PlayerFSM _fsm;
        
        public IdleState(PlayerFSM fsm)
        {
            _fsm = fsm;
        }

        public void EnterState()
        {
            Debug.Log("IdleState 진입");
        }

        public void UpdateState()
        {
            if (_fsm.GetMoveInput().magnitude > 0)
            {
                _fsm.ChangeState(new MoveState(_fsm));
            }
        }

        public void ExitState()
        {
            Debug.Log("IdleState 탈출");
        }
    }
}
