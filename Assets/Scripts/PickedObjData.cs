using System.Collections.Generic;
using UnityEngine;

public class PickedObjData : MonoBehaviour
{
    public static PickedObjData Instance;

    private Dictionary<ObjectsToPick, bool> pickedObjects = new Dictionary<ObjectsToPick, bool>();

    private ObjectsToPick currentPickedObj = ObjectsToPick.None;
    public ObjectsToPick CurrentPickedObj => currentPickedObj;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            foreach (ObjectsToPick obj in System.Enum.GetValues(typeof(ObjectsToPick)))
            {
                pickedObjects[obj] = false;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void MarkAsPicked(ObjectsToPick obj)
    {
        if (pickedObjects.ContainsKey(obj))
        {
            pickedObjects[obj] = true;
            currentPickedObj = obj;
            HandInventory.Instance.ShowObjectInHand(currentPickedObj);
        }
    }

    public void MarkAsThrowed(ObjectsToPick obj, bool state)
    {
        if (pickedObjects.ContainsKey(obj))
        {
            pickedObjects[obj] = false;

            ObjectsToPick oldPickedObj = currentPickedObj;

            if (currentPickedObj == obj)
            {
                currentPickedObj = ObjectsToPick.None;
            }

            HandInventory.Instance.DisableObjectInHand(oldPickedObj);

            if (state)
            {
                HandInventory.Instance.DisableGameObjectInHand(oldPickedObj);
            }
        }
    }

    public bool WasPicked(ObjectsToPick obj)
    {
        return pickedObjects.TryGetValue(obj, out bool picked) && picked;
    }

    public Dictionary<ObjectsToPick, bool> GetPickedObjects()
    {
        return pickedObjects;
    }
}
