
using UnityEngine;

public class FishPool : PoolComponent<FishController>
{
    [SerializeField] private FishFactory fishFactory;

    protected override void OnClear(FishController obj)
    {
        Destroy(obj.gameObject);
    }

    protected override FishController OnCreate()
    {
        return fishFactory.Create();
    }

    protected override void OnRelease(FishController obj)
    {
        obj.gameObject.SetActive(false);
    }

    protected override void OnGet(FishController obj)
    {
        obj.gameObject.SetActive(true);
    }
}