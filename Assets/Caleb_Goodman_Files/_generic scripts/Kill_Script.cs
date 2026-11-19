using UnityEngine;


namespace CalebGoodman
{
    public class Kill_Script : MonoBehaviour
    {
        public float timeToDeath = 2;
        float runningTime = 0;

        private void Update()
        {
            runningTime += Time.deltaTime;
            if (runningTime >= timeToDeath) RemoveObject();
        }

        void RemoveObject() //Destroys or disables gameobject comment out option not in use
        {
            // Destroy gameObject
            Destroy(gameObject);

            //Disable gameObject
            //gameObject.SetActive(false);
        }
    }
}
