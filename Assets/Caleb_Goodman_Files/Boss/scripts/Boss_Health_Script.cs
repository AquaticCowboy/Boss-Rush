using UnityEngine;

namespace CalebGoodman
{
    public class Boss_Health_Script : MonoBehaviour
    {
        public int maxHealth = 10;
        int currentHealth;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerDamage")) TakeDamage();
            if (currentHealth <= 0) BossDie();
        }

        void TakeDamage()
        {
            currentHealth -= 1;
            Debug.Log("Boss hit");
        }

        void BossDie()
        {
            Debug.Log("The Boss Is dead");
        }
    }
}
