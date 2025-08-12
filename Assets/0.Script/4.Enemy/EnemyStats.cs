using UnityEngine;

namespace Enemy
{
    [System.Serializable]
    public class EnemyStats
    {
        public string enemyName;
        public int attackPower;
        public int defense;
        public int maxHealth;
        public float moveSpeed;
        public float attackSpeed;
        public string attribute;
    }

    [System.Serializable]
    public class EnemyData
    {
        public EnemyStats[] enemies;
    }
}