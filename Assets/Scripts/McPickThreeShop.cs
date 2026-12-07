using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class McPickThreeShop : MonoBehaviour
{
    //public int coins;

    public PlayerInventory playerInventory;
    public TMP_Text coinUI;
    public ShopItemSO[] shopItemSO = new ShopItemSO[3];
   
    public GameObject[] shopButtonGameObject;
    public Button[] buttons;
    public Image[] images;

    public ShopButton downgradeButton;
    public ShopButton minorUpgradeButton;
    public ShopButton majorUpgradeButton;

    
    public List<ShopButton> shopButtons = new List<ShopButton>(3);

   // public ShopItemSO[] upgrades;
   // public ShopItemSO[] downgrades;

    public List<ShopItemSO> downgrades;
    public List<ShopItemSO> upgrades;
    public List<ShopItemSO> remainingUpgrades;




    public GameObject ShopMenu;
    public TMP_Text totalMoney;
    public bool shopExplainerSpawnedOnce;
    public GameObject shopExplainer;
    public DoubleEdgedButton[] doubleEdgedButton = new DoubleEdgedButton[2];
    public int itemChoice;

    public EnemySpawn enemySpawn;
    public ShopItemSO flameThrower;
   

    void Start()
    {
        
        //playerInventory.downgradesPurchased = 0;
        //coinUI.text = "Coins: " + coins.ToString();
       // coinUI.text = "Coins: " + playerInventory.downgradesPurchased.ToString();
        shopExplainerSpawnedOnce = false;
        enemySpawn = FindAnyObjectByType<EnemySpawn>();

        ChooseItems();
        LoadPanels();

        for (int i = 0; i < shopItemSO.Length; i++)
        {
            shopButtonGameObject[i].SetActive(true);
            shopItemSO[i].numberPurchased = 0;

        }
        //CheckPurchaseable();
    }

    private void OnEnable()
    {
        enemySpawn = FindAnyObjectByType<EnemySpawn>();

        ChooseItems();
        LoadPanels();
        //coinUI.text = "Coins: " + playerInventory.downgradesPurchased.ToString();
     // CheckPurchaseable();
     /*
        if (!shopExplainerSpawnedOnce)
        {

            EnableShopExplainer();
            shopExplainerSpawnedOnce=true;
        }
     */

    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
    public void AddCoins()
    {
        playerInventory.downgradesPurchased++;
        coinUI.text = "Coins: " + playerInventory.downgradesPurchased.ToString();
        CheckPurchaseable();
    }
    public void LoadPanels()
    {
        
        for (int i = 0; i < (shopItemSO.Length); i++)
        { 
             shopButtons[i].TitleText.text = shopItemSO[i].title;
            //shopButton[i].ShopImage = images[i];
            // shopButtons[i].PriceText.text = (shopItemSO[i].cost * -1).ToString();

            shopButtons[i].shopItem = shopItemSO[i];
            shopButtons[i].ShopImage.sprite = shopItemSO[i].itemSprite;
            shopButtons[i].DescriptionText.text = shopItemSO[i].description;

        }
        


    }
    public void ChooseItems()
    {
        //there are only three buttons so I 'm just manually assinging them here

        /*
        shopItemSO[0] = downgrades[Random.Range(0, downgrades.Count)];
        shopItemSO[1] = upgrades[Random.Range(0, upgrades.Count)];
        shopItemSO[2] = downgrades[Random.Range(0, downgrades.Count)];
        shopItemSO[3] = upgrades[Random.Range(0, upgrades.Count)];
        */
        // Debug.Log("Remaining Upgrades Before Equalizing " + remainingUpgrades.Count);
        remainingUpgrades = upgrades.ToList();

        if (enemySpawn.waveNumber == enemySpawn.lastWaveNumber) //Choose only flame thrower
        {
            for (int i = 0; i < 3; i++)
            {
                
                Debug.Log("item choice " + itemChoice);

                shopItemSO[i] = flameThrower;
                //remainingUpgrades.Remove(shopItemSO[i]);
            }
        }
        else // choose all other items
        {
            for (int i = 0; i < 3; i++)
            {
                itemChoice = Random.Range(0, remainingUpgrades.Count);
                Debug.Log("item choice " + itemChoice);

                shopItemSO[i] = remainingUpgrades[itemChoice];
                remainingUpgrades.Remove(shopItemSO[i]);
            }
        }
        
       // Debug.Log("Remaining Upgrades After Equalizing " + remainingUpgrades.Count);
       


        

        // shopItemSO[1] = upgrades[Random.Range(0, upgrades.Count)];
        // shopItemSO[2] = upgrades[Random.Range(0, upgrades.Count)];






    }
    public void PurchaseItem(int btnNo)
    {

        //shopItemSO[btnNo].numberPurchased++;

        // foreach (ShopButton shopButton in doubleEdgedButton[btnNo].shopButtons) 
        // {
        shopButtons[btnNo].shopItem.OnPurchase();
            //shopButton.shopItem.playerInventory = playerInventory;
           // shopButton.shopItem.OnPurchase();
        //}

        /* 
        if (shopItemSO[btnNo].title == "Health")
        {
            Debug.Log("item type: " + shopItemSO[btnNo].title);
            playerInventory.lives++;
        }
        */
    }

    public void CheckPurchaseable()
    {
        for (int i = 0; i < shopItemSO.Length; i++)
        {
            if (playerInventory.downgradesPurchased >= shopItemSO[i].cost)
            {
                buttons[i].interactable = true;
            }
            else
            {
                buttons[i].interactable = false;
            }

          }

    }
    public void ExitShop()
    {
       // SetMultiplierModifiers();
        
        Time.timeScale = 1;
        ShopMenu.SetActive(false);
    }
    void SetMultiplierModifiers()
    {
        playerInventory.multiplierAdder = 0;
        playerInventory.multiplierMultiplier = 1;
        foreach (ShopItemSO shopitem in downgrades)
        {
            
            if (shopitem.numberPurchased >= 1)
            {
                playerInventory.multiplierAdder += shopitem.multiplierAdder;
                playerInventory.multiplierMultiplier += shopitem.multiplierMultiplier;
            }
            else
            {

            }
        }

    }

    public void EnableShopExplainer()
    {
        shopExplainer.SetActive(true);
        shopExplainerSpawnedOnce = true;
    }
    
    public void ClearAllDowngrades()
    {
        //Need the ToList() function here in order to remove items from an actively iterating list.
        foreach (var shopitem in playerInventory.currentShopItems.ToList())
        {
           shopitem.OnClearDowngrade();
        }
    }
    
    public void SelectOption()
    {

    }



    //New Functions dealing with modifiers




}
