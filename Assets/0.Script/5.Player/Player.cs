using System;
using UnityEngine;

namespace Player
{
    public class Player : MonoBehaviour
    {
        public PlayerData data;
    }

    [Serializable]
    public class PlayerData
    {
        public float moveSpeed;
        public float hp;
        public float def;
        public float jumpForce;
        public float power;
    }
}