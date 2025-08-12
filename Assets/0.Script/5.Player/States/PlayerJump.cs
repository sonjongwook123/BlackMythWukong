using System.Collections;
using UnityEngine;

namespace Player
{
    public class PlayerJump : MonoBehaviour
    {
        public PlayerFSM _fsm;
        public float _jumpDuration = 0.8f;
        private float _jumpHeight;
        private float _elapsedTime = 0f;

        private Coroutine jumpCorWrap;

        public void EnterJump()
        {
            _jumpHeight = _fsm.player.data.jumpForce;
            _elapsedTime = 0f;
            
            if(jumpCorWrap != null)
            {
                StopCoroutine(jumpCorWrap);
            }
            jumpCorWrap = StartCoroutine(JumpCor());
        }

        IEnumerator JumpCor()
        {
            float startY = _fsm.transform.position.y;

            while (_elapsedTime <= _jumpDuration)
            {
                _elapsedTime += Time.deltaTime;
                float progress = _elapsedTime / _jumpDuration;
                float newY = startY + _jumpHeight * (4 * progress * (1 - progress));

                Vector3 newPosition = new Vector3(_fsm.transform.position.x, newY, _fsm.transform.position.z);
                _fsm.transform.position = newPosition;

                if (_fsm.groundCast.GetIsGrounded())
                {
                    yield break;
                }
                yield return null;
            }
        }
    }
}