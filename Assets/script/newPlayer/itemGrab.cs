using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemGrab : MonoBehaviour
{
    public Transform holdPoint;
    public GameObject heldObject = null;
    [SerializeField]  private GameObject objectToPickup = null;
    
    // Start is called before the first frame update
    void Start()
    {
        heldObject = GetComponent<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.P))
        {
            
            if (heldObject == null)
            {
                grabbing();
            }
        }
    }

    void grabbing()
    {
        heldObject = objectToPickup;
        objectToPickup=null;
        heldObject.transform.transform.position = holdPoint.position;
        heldObject.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Item>(out Item item))
        {
            objectToPickup = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Item>(out Item item))
        {
            objectToPickup = null;
        }
    }
}
