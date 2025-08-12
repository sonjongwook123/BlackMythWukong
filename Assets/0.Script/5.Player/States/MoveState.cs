using UnityEngine;

namespace Player
{
    public class MoveState : IState
    {
        private PlayerFSM _fsm;
        private Vector3 cameraForward;
        private Vector3 cameraRight;

        public MoveState(PlayerFSM fsm)
        {
            _fsm = fsm;
        }

        public void EnterState()
        {
            _fsm.playerAnimator.PlayAnimation(Enums.ActorAnimationType.Run);
        }

        public void UpdateState()
        {
            if (_fsm.GetMoveInput() == Vector2.zero)
            {
                _fsm.ChangeState(new IdleState(_fsm));
            }
            else
            {
                SetCameraRotation();
                Vector2 moveInput = _fsm.GetMoveInput();
                Vector3 moveDirection = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;//new Vector3(moveInput.x, 0, moveInput.y).normalized;
                _fsm.transform.position += moveDirection * _fsm.player.data.moveSpeed * Time.deltaTime;

                if (_fsm.GetMouseInput().magnitude == 0)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                    _fsm.transform.rotation = Quaternion.Slerp(_fsm.transform.rotation, targetRotation, 10 * Time.deltaTime);
                }
            }
        }

        void SetCameraRotation()
        {
            cameraForward = Camera.main.transform.forward;
            cameraRight = Camera.main.transform.right;
            cameraForward.y = 0;
            cameraRight.y = 0;
            cameraForward.Normalize();
            cameraRight.Normalize();
        }

        public void ExitState()
        {
            _fsm.playerAnimator.StopAnimation(Enums.ActorAnimationType.Run);
        }
    }
}