
using UnityEngine;
using Random = UnityEngine.Random;


public class RandomSpin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(Random.value * 360, Random.value * 360, Random.value * 360), 0.35f);


    }
}
