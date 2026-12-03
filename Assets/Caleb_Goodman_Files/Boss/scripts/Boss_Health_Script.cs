using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace CalebGoodman
{
    public class Boss_Health_Script : MonoBehaviour
    {
        [SerializeField] UnityEvent BossDeath;
        [SerializeField]UnityEvent StartStagger;
        [SerializeField] BossActionScript BAS;
        

        [Header("Health Trackers")]
        public int phase1Health = 1;
        public int phase2Health = 5;
        public int phase3Health = 3;
        [SerializeField]int currentHealth;

        [Header("Stun Mechanics")]
        public int maxHits = 3;
        int currentHits = 0;

        [Header("Teleports")]
        [SerializeField] Transform[] teleportPoints;
        int teleportPointCount;

        [Header("Shield")]
        [SerializeField]GameObject shield;
        [SerializeField] int shieldHealth;

        [Header("ShieldBat Properties")]
        [SerializeField] GameObject shieldBat;
        [SerializeField] Transform[] shieldBatSpawns;

        [Header("Bools")]
        public bool isShielded;

        private void Awake()
        {
            currentHealth = phase1Health;
            teleportPointCount = teleportPoints.Count();
            ActivateShield();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("PlayerDamage") && !isShielded && currentHits < maxHits) TakeDamage();
            if (currentHealth <= 0) ChangePhase();
        }

        void TakeDamage()
        {
            currentHealth--;
            currentHits++;
            if (currentHits >= maxHits) { Teleport(); SpawnBats();  currentHits = 0; }
            Debug.Log("Boss hit");
        }

        void ChangePhase()
        {
            switch (BAS.currentPhase)
            {
                case phases.phase1:
                    Debug.Log("Start phase 2");
                    BAS.currentPhase = phases.phase2;
                    currentHealth = phase2Health;
                    break;
                case phases.phase2:
                    Debug.Log("Start Phase 3");
                    BAS.currentPhase = phases.phase3;
                    currentHealth = phase3Health;
                    StartStagger.Invoke();
                    break;
                case phases.phase3:
                    Die();
                    return;
            }
            Teleport();
            SpawnBats();
        }

        public void ActivateShield()
        {
            shield.SetActive(true);
            isShielded = true;
        }
        public void DeActivateShield()
        {
            shield.SetActive(false);
            isShielded = false;
        }

        public void ShieldBreak()
        {
            shieldHealth--;
            if (shieldHealth <= 0) DeActivateShield();
        }

        [ContextMenu("spawn bats")]
        public void SpawnBats()
        {
            if (shieldHealth > 0) return;
            shieldHealth = 0;
            for (int i = 0; i < shieldBatSpawns.Count(); i++)
            {
                shieldHealth++;
                GameObject newBat = Instantiate(shieldBat, shieldBatSpawns[i].position, Quaternion.identity);
                ShieldBat_Script batScript = newBat.GetComponent<ShieldBat_Script>();
                batScript.shieldBreak.AddListener(ShieldBreak);
                newBat.transform.LookAt(transform.position);
            }

            ActivateShield();
        }

        [ContextMenu("Teleport")]
        public void Teleport()
        {
            int destinationID = Random.Range(0, teleportPointCount);
            transform.position = teleportPoints[destinationID].position;
        }

        void Die()
        {
            BossDeath.Invoke();
        }
    }

    
}
