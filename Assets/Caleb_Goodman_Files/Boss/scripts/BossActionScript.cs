using System.Linq;
using UnityEngine;

namespace CalebGoodman
{
    public enum phases
    {
        phase1,phase2,phase3
    }

    public class BossActionScript : MonoBehaviour
    {
        GameObject _player;

        [Header("Spawnable Objects")]
        [SerializeField] GameObject BigBullet;
        [SerializeField] GameObject WaveAttack;
        [SerializeField] GameObject Golem;
        [SerializeField] Transform[] golemSpawns;

        [Header("StateMachine and Logic")]
        [SerializeField] public phases currentPhase = phases.phase1;
        [SerializeField] float actionTimer = 1f;
        float runningActionTime = 0;
        [SerializeField]float phase3ActionSpeedModifier = 2f;

        [Header("Action Percent Chances - Ensure all values sum to less than or equal to 100")]
        [SerializeField] float bigBulletChance = 45f;
        [SerializeField] float waveChance = 35f;
        [SerializeField] float golemChance = 20f;

        [Header("Transform References")]
        [SerializeField] Transform bulletSpawnRef;
        [SerializeField] Transform waveSpawnRef;

        private void Awake()
        {
            _player = GameObject.Find("Player");
        }

        private void Update()
        {
            HandleActions();
        }
        private void HandleActions()
        {
            runningActionTime += (currentPhase != phases.phase3) ? Time.deltaTime : phase3ActionSpeedModifier * Time.deltaTime;
            if(runningActionTime >= actionTimer)
            {
                Debug.Log("Preform Action");
                SelectAttack();
                runningActionTime = 0;
            }
        }

        private void SelectAttack()
        {
            if (currentPhase == phases.phase1) { ShootBigBullet(); return; }

            float attackSelect = Random.Range(1.0f, 100.0f);
            float attack1 = bigBulletChance;
            float attack2 = attack1 + waveChance;
            float attack3 = attack2 + golemChance;

            if(attackSelect <= attack1)
            {
                ShootBigBullet();
            }else if (attackSelect <= attack2)
            {
                CreateWave();
            } else if (attackSelect <= attack3)
            {
                SpawnGolem();
            }
            
        }

        private void ShootBigBullet()
        {
            GameObject newBullet = Instantiate(BigBullet, bulletSpawnRef.position, Quaternion.identity);
            newBullet.transform.LookAt(_player.transform.position);
        }

        private void CreateWave()
        {
            GameObject newWave = Instantiate(WaveAttack, waveSpawnRef.position, Quaternion.identity);
            newWave.transform.LookAt(_player.transform.position);
        }

        private void SpawnGolem()
        {
            int spawnSelect = Random.Range(0, golemSpawns.Count());
            GameObject newGolem = Instantiate(Golem, golemSpawns[spawnSelect].position, Quaternion.identity);
            newGolem.transform.LookAt(_player.transform.position);
        }
    }
}
