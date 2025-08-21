using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.SceneManagement;

public class InAppPurchase : MonoBehaviour, IStoreListener
{
    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

    public static string kProductIDConsumable = "consumable";
    public static string kProductIDNonConsumable = "nonconsumable";
    public static string kProductIDSubscription = "subscription";
    /// <summary>
    /// //Capital letters are not used in id's//////////////
    /// </summary>
    //Inapp Ids
    public static string remove_ads = "removeads";
    public static string unlock_full_game = "unlockall";
    public static string unlock_all_cars = "unlockallcars";
    public static string unlock_all_levels = "unlockalllevels";
    public static string unlock_all_classiclevels = "unlockallclassiclevels";
    public static string unlock_all_modernlevels = "unlockallmodernlevels";
    public static string unlock_cashpack1 = "cash_pack1";
    public static string unlock_cashpack2 = "cash_pack2";
    public static string unlock_cashpack3 = "cash_pack3";
    public static string unlock_cashpack4 = "cash_pack4";
    public static string unlock_goldpack1 = "gold_pack1";
    public static string unlock_goldpack2 = "gold_pack2";
    public static string unlock_goldpack3 = "gold_pack3";
    public static string unlock_goldpack4 = "gold_pack4";




    public static bool Remove_specialOffer_btn;

    private static string kProductNameAppleSubscription = "com.unity3d.subscription.new";


    private static string kProductNameGooglePlaySubscription = "com.unity3d.subscription.original";

    public static InAppPurchase instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    void Start()
    {
        try
        {
            if (m_StoreController == null)
            {
                // Start1();
                InitializePurchasing();
            }
            Remove_specialOffer_btn = false;
        }
        catch
        {

        }

    }
    public string environment = "production";

    async void Start1()
    {
        try
        {
            var options = new InitializationOptions()
                .SetEnvironmentName(environment);

            await UnityServices.InitializeAsync(options);
        }
        catch (Exception exception)
        {
            // An error occurred during services initialization.
        }
    }
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
    }
    public void InitializePurchasing()
    {
        //try{

        if (IsInitialized())
        {

            return;
        }


        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
        builder.AddProduct(kProductIDConsumable, ProductType.Consumable);
        builder.AddProduct(kProductIDNonConsumable, ProductType.NonConsumable);

        /////////////// Inapp initializer

        builder.AddProduct(remove_ads, ProductType.NonConsumable);
        builder.AddProduct(unlock_full_game, ProductType.NonConsumable);
        builder.AddProduct(unlock_all_cars, ProductType.NonConsumable);
        builder.AddProduct(unlock_all_levels, ProductType.NonConsumable);
        builder.AddProduct(unlock_all_classiclevels, ProductType.NonConsumable);
        builder.AddProduct(unlock_all_modernlevels, ProductType.NonConsumable);
        builder.AddProduct(unlock_cashpack1, ProductType.Consumable);
        builder.AddProduct(unlock_cashpack2, ProductType.Consumable);
        builder.AddProduct(unlock_cashpack3, ProductType.Consumable);
        builder.AddProduct(unlock_cashpack4, ProductType.Consumable);
        builder.AddProduct(unlock_goldpack1, ProductType.Consumable);
        builder.AddProduct(unlock_goldpack2, ProductType.Consumable);
        builder.AddProduct(unlock_goldpack3, ProductType.Consumable);
        builder.AddProduct(unlock_goldpack4, ProductType.Consumable);
        //builder.AddProduct(kProductIDSubscription, ProductType.Subscription, new IDs(){
        //        { kProductNameAppleSubscription, AppleAppStore.Name },
        //        { kProductNameGooglePlaySubscription, GooglePlay.Name },
        //    });

        UnityPurchasing.Initialize(this, builder);
        //}
        //catch{

        //}

    }


    private bool IsInitialized()
    {
        try
        {
            return m_StoreController != null && m_StoreExtensionProvider != null;
        }
        catch
        {
            return false;
        }
    }




    //Call inapp methods
    public void Remove_Ads()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(remove_ads);
            }
        }
        catch
        {

        }
    }
    public void BuyFullGame()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_full_game);
            }
        }
        catch
        {

        }
    }
    public void BuyAllCars()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_all_cars);
            }
        }
        catch
        {

        }
    }
    public void BuyAllLevels()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_all_levels);
            }
        }
        catch
        {

        }
    }
    public void BuyAllClassicLevels()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_all_classiclevels);
            }
        }
        catch
        {

        }
    }
    public void BuyAllModernLevels()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_all_modernlevels);
            }
        }
        catch
        {

        }
    }
    public void BuyGoldPack1()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_goldpack1);
            }
        }
        catch
        {

        }
    }
    public void BuyGoldPack2()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_goldpack2);
            }
        }
        catch
        {

        }
    }
    public void BuyGoldPack3()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_goldpack3);
            }
        }
        catch
        {

        }
    }
    public void BuyGoldPack4()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_goldpack4);
            }
        }
        catch
        {

        }
    }
    public void BuyCashPack1()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_cashpack1);
            }
        }
        catch
        {

        }
    }
    public void BuyCashPack2()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_cashpack2);
            }
        }
        catch
        {

        }
    }
    public void BuyCashPack3()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_cashpack3);
            }
        }
        catch
        {

        }
    }
    public void BuyCashPack4()
    {
        try
        {
            if (Application.internetReachability != NetworkReachability.NotReachable)
            {
                BuyProductID(unlock_cashpack4);
            }
        }
        catch
        {

        }
    }


    void BuyProductID(string productId)
    {

        if (IsInitialized())
        {

            Product product = m_StoreController.products.WithID(productId);


            if (product != null && product.availableToPurchase)
            {
                //Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));

                m_StoreController.InitiatePurchase(product);
            }

            else
            {

                //Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
            }
        }

        else
        {

            //Debug.Log("BuyProductID FAIL. Not initialized.");
        }
    }



    public void RestorePurchases()
    {

        if (!IsInitialized())
        {

            //Debug.Log("RestorePurchases FAIL. Not initialized.");
            return;
        }


        //if (Application.platform == RuntimePlatform.IPhonePlayer ||
        //    Application.platform == RuntimePlatform.OSXPlayer)
        //{

        //    //Debug.Log("RestorePurchases started ...");


        //    var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();

        //    apple.RestoreTransactions((result) =>
        //    {

        //        //Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
        //    });
        //}

        else
        {

            //Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
        }
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {

        //Debug.Log("OnInitialized: PASS");

        m_StoreController = controller;

        m_StoreExtensionProvider = extensions;
    }


    public void OnInitializeFailed(InitializationFailureReason error)
    {

        //Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
    }


    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {

        if (String.Equals(args.purchasedProduct.definition.id, kProductIDConsumable, StringComparison.Ordinal))
        {
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }
        Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        /////////////////////  inapp succecced conditionsw

        if (String.Equals(args.purchasedProduct.definition.id, remove_ads, StringComparison.Ordinal))
        {
            MenuManger.Instance.RemoveAds();
            MenuManger.Instance.removeAdsButton.SetActive(false);
            MenuManger.Instance.removeAdsButton2.interactable = false;
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_full_game, StringComparison.Ordinal))
        {
            if (MenuManger.Instance)
            {
                MenuManger.Instance.UnlockAll();
                MenuManger.Instance.megapackbutton.SetActive(false);
                MenuManger.Instance.megaPackpanel.SetActive(false);
            }
            else if (GameManager.instance)
            {
                GameManager.instance.unlockall();
                GameManager.instance.LevelPauseBuyButton.SetActive(false);
            }
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_all_cars, StringComparison.Ordinal))
        {
            if (MenuManger.Instance)
            {
                MenuManger.Instance.UnlockVehicles();
                MenuManger.Instance.UnlockallCars.SetActive(false);
                MenuManger.Instance.UnlockallCars2.interactable = false;
            }
            else if (GameManager.instance)
            {
                GameManager.instance.unlockallcars();
                GameManager.instance.LevelCompleteBuyButton.SetActive(false);
            }
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_all_levels, StringComparison.Ordinal))
        {
            if (LevelSelection.instance)
            {
                LevelSelection.instance.UnLockAllLevels();
                LevelSelection.instance.UnLockAllCurrentStageLevels();
            }
            else if (GameManager.instance)
            {
                GameManager.instance.unlockallLevels();
                GameManager.instance.LevelFailedBuyButton.SetActive(false);
            }
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_all_classiclevels, StringComparison.Ordinal))
        {
            LevelSelection.instance.UnLockAllCurrentStageLevels();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_all_modernlevels, StringComparison.Ordinal))
        {
            LevelSelection.instance.UnLockAllCurrentStageLevels();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_goldpack1, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingGoldPack1();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_goldpack2, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingGoldPack2();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_goldpack3, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingGoldPack3();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_goldpack4, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingGoldPack4();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_cashpack1, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingCashPack1();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_cashpack2, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingCashPack2();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_cashpack3, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingCashPack3();
        }
        else if (string.Equals(args.purchasedProduct.definition.id, unlock_cashpack4, StringComparison.Ordinal))
        {
            MenuManger.Instance.BuyingCashPack4();
        }
        else
        {
            Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
        }

        return PurchaseProcessingResult.Complete;
    }


    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
    }

}

