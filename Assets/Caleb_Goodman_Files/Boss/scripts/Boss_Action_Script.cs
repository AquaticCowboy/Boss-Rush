using UnityEngine;
using CalebGoodman;
using Unity.VisualScripting;
using System.Collections;


namespace CalebGoodman {
    public class Boss_Action_Script : MonoBehaviour
    {
        [Header("Bullet Spawn Properties")]
        [SerializeField] GameObject[] bulletTypeList;
        public int bulletID = 0;
        [SerializeField] Transform BulletSpawnRef;
        public float spawnDistance = 1;

        [Header("SpreadShot Properties")]
        public float spreadShotAngle = 360f;
        public int spreadshotBulletNum = 6;
        public float fireRate = .5f;
        float spreadShotTimer = 0;


        [Header("Booleans")]
        bool isAgressive = true;

        private void Start()
        {
            StartCoroutine(SpawnBulletWave());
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

        IEnumerator SpawnBulletWave()
        {
            yield return new WaitForSeconds(fireRate);
            if (isAgressive) BulletWave();

            StartCoroutine(SpawnBulletWave());
        }
    }
}
