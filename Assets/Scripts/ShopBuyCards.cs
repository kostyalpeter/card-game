using UnityEngine;

public class ShopBuyCards : MonoBehaviour
{
    public CardStats cardStats;
    public void Buy()
    {
        Shop shop = FindAnyObjectByType<Shop>();
        ShopCard shopCard = GetComponent<ShopCard>();

        if (shopCard == null)
        {
            if (cardStats.CardLevel >= 9)
            {
                Notify(shop, "Ez a kártya már maximális szintű");
                return;
            }

            int price = cardStats.CardLevel <= 2 ? 3 : cardStats.CardLevel <= 5 ? 4 : 5;
            if (!TryPay(shop, price))
            {
                return;
            }

            Purchase();
            Notify(shop, $"Kártya fejlesztve (-{price} arany)");
        }
        else
        {
            CardUpgrade upgrade = cardStats.GetComponent<CardUpgrade>();
            Card card = cardStats.GetComponent<Card>();

            int price = shopCard.cardType == ShopCard.CardType.none ? 4 : 6;
            if (!TryPay(shop, price))
            {
                return;
            }

            card.locked = false;
            upgrade.cardUpgrades = shopCard.cardType switch
            {
                ShopCard.CardType.Purple => CardUpgrade.CardUpgrades.PurpleGalaxy,
                ShopCard.CardType.Red => CardUpgrade.CardUpgrades.RedGalaxy,
                ShopCard.CardType.Green => CardUpgrade.CardUpgrades.GreenGalaxy,
                _ => CardUpgrade.CardUpgrades.none
            };
            gameObject.SetActive(false);
            Notify(shop, $"Új kártya a pakliban (-{price} arany)");
        }
    }

    bool TryPay(Shop shop, int price)
    {
        if (Shop.Gold < price)
        {
            Notify(shop, $"Nincs elég arany: {price} kell, {Shop.Gold} van");
            return false;
        }

        Shop.Gold -= price;
        return true;
    }

    void Notify(Shop shop, string message)
    {
        if (shop != null)
        {
            shop.ShowMessage(message);
        }
    }

    public void Purchase()
    {
        cardStats.CardLevel++;
        Debug.Log("Card Bought");
        gameObject.SetActive(false);
    }
}
