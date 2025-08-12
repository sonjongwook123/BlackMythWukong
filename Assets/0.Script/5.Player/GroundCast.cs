using UnityEngine;

namespace Player
{
    public class GroundCast : MonoBehaviour
    {
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private float _castDistance = 0.2f;
        [SerializeField] private float _raycastOffset = 0.25f;

        public bool GetIsGrounded()
        {
            Vector3 origin = transform.position;

            Vector3 frontLeft = origin + new Vector3(-_raycastOffset, 0, _raycastOffset);
            Vector3 frontRight = origin + new Vector3(_raycastOffset, 0, _raycastOffset);
            Vector3 backLeft = origin + new Vector3(-_raycastOffset, 0, -_raycastOffset);
            Vector3 backRight = origin + new Vector3(_raycastOffset, 0, -_raycastOffset);

            return Physics.Raycast(frontLeft, Vector3.down, _castDistance, _groundLayer) ||
            Physics.Raycast(frontRight, Vector3.down, _castDistance, _groundLayer) ||
            Physics.Raycast(backLeft, Vector3.down, _castDistance, _groundLayer) ||
            Physics.Raycast(backRight, Vector3.down, _castDistance, _groundLayer);
        }
    }
}