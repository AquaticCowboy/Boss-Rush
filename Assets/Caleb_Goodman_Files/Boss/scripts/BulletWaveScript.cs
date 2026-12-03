using UnityEngine;
using CalebGoodman;
using Unity.VisualScripting;
using System.Collections;


namespace CalebGoodman {
    public class BossBulletWaveScript : MonoBehaviour
    {
        [SerializeField] BossActionScript BAS;
        [Header("Bullet Spawn Properties")]
        [SerializeField] GameObject[] bulletTypeList;
        public int bulletID = 0;
        [SerializeField] Transform BulletSpawnRef;
        public float spawnDistance = 1;

        [Header("SpreadShot Properties")]
        public float spreadShotAngle = 360f;
        public int spreadshotBulletNum = 6;
        public float fireRate = .5f;

        [Header("Wave Modifiers")]
        public float rotationDegreesPerSecond = 20f;
        public float waveDirectionReverseInterval = 0.5f;

        [Header("Booleans")]
        public bool canShoot = false;
        public bool rotate = false;

        private void Start()
        {
            StartCoroutine(SpawnBulletWave());
        }

        private void Update()
        {
            RotateWave();
        }
        
        void BulletWave()
        {
            float _angleStep = -spreadShotAngle / (spreadshotBulletNum - 1);
            float _startingAngle = spreadShotAngle / 2f;

            for(int i = 0; i < spreadshotBulletNum; i++)
            {
                float _angle = _startingAngle + (_angleStep * i);
                Quaternion _rotation = Quaternion.AngleAxis(_angle, Vector3.up);

                Vector3 _direction = _rotation * transform.forward;

                SpawnBullet(_direction);
            }
        }
        void SpawnBullet(Vector3 direction)
        {
            Vector3 BulletSpawn = BulletSpawnRef.position;
            GameObject bulletType = bulletTypeList[bulletID];

            GameObject newBullet = Instantiate(bulletType, BulletSpawn, Quaternion.LookRotation(direction));
            
        }

        void RotateWave()
        {
            if (BAS.currentPhase != phases.phase1)
            {
                transform.Rotate(0, rotationDegreesPerSecond * Time.deltaTime, 0);
            }
        }

        [ContextMenu("StaggerMode")]
        public void BeginStaggerMode()
        {
            StartCoroutine(StaggerWaveMode());
        }

        IEnumerator SpawnBulletWave()
        {
            yield return new WaitForSeconds(fireRate);
            if (canShoot) BulletWave();

            StartCoroutine(SpawnBulletWave());
        }
        
        IEnumerator StaggerWaveMode()
        {
            yield return new WaitForSeconds(waveDirectionReverseInterval);
            rotationDegreesPerSecond *= -1;
            StartCoroutine(StaggerWaveMode());
        }
    }
}
