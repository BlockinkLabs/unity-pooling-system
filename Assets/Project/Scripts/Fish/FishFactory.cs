
using UnityEngine;

public class FishFactory : MonoBehaviour
{
    [SerializeField] private FishController fishPrefab;

    public FishController Create()
    {
        FishController instance = Instantiate(fishPrefab);
        return instance;
    }
}