using System.Collections;
using System.Collections.Generic;
using UnityEngine; //System.Collections et System.Collections.Generic : pour utiliser les collections et les coroutines.

// UnityEngine: indispensable pour tout script Unity.

public class SegmentGenerator : MonoBehaviour 
{
    public GameObject[] segment; //Tableau de prefabs de segments que tu peux assigner dans l’Inspector
    [SerializeField] int zPos = 50; //Position Z où sera créé le premier segment.
    //SerializeField permet d’afficher la variable dans l’Inspector même si elle est privée ou interne.
    
        [SerializeField] bool creatingSegment = false;//Booléen qui sert de verrou pour éviter de lancer plusieurs coroutines en même temps.
    [SerializeField] int segmentNum; //Variable où sera stocké le numéro du segment choisi au hasard.


    void Update()
    {
        if (creatingSegment == false)
        {
            creatingSegment = true;
            StartCoroutine(SegmentGen());
        }

    }

    IEnumerator SegmentGen()
    {
        segmentNum = Random.Range(0, 3);
        Instantiate(segment[segmentNum], new Vector3(0, 0, zPos), Quaternion.identity);
        zPos += 50;
        yield return new WaitForSeconds(3);
        creatingSegment = false;
    }

}
