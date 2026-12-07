using UnityEngine;

[CreateAssetMenu(fileName = "shopMenu", menuName = "Shop Items/FlameThrower")]
public class SoFlameThrower : ShopItemSO
{

    //public float airStreamSizeIncrement;
    //public ShopItemSO flameThrower;
    public override void OnClearDowngrade()
    {
        base.OnClearDowngrade();
    }

    public override void OnPurchase()
    {
        base.OnPurchase();
        //playerInventory.airBulletSize += airStreamSizeIncrement;
        shop.upgrades.Add(this);

    }
}
