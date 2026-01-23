using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class carSpawner : MonoBehaviour
{

    public GameObject carPrefab;

    // Start is called before the first frame update
    void Start()
    {
        Instantiate(carPrefab, transform.position, transform.rotation, transform);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
