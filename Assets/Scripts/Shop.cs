using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using System.Threading;
using System.Security.Cryptography;
using Unity.Hierarchy;

public class Shop : MonoBehaviour, ISaveable
{
    public static int Gold;
    public TMP_Text GoldText;
    public TMP_Text MessageText;
    string message = "";
    float messageUntil;
    Time time;
    public GameObject game1;
    public GameObject game2;
    public GameObject game3;
    public List<GameObject> UseCards = new List<GameObject>();
    public List<GameObject> Cards = new List<GameObject>();
    public GameObject ShopPos1;
    public GameObject ShopPos2;
    public GameObject ShopPos3;
    public GameObject ShopPos4;
    Dictionary<GameObject, Vector3> originalPositions = new Dictionary<GameObject, Vector3>();
    Transform pos;
    void Start()
    {
        time = GetComponent<Time>();
    }

    void Update()
    {
        bool showing = UnityEngine.Time.unscaledTime < messageUntil;
        if (MessageText != null)
        {
            GoldText.text = Gold.ToString("0");
            MessageText.text = showing ? message : "";
        }
        else
        {
            GoldText.text = showing ? message : Gold.ToString("0");
        }
    }

    public void ShowMessage(string text, float duration = 2f)
    {
        message = text;
        messageUntil = UnityEngine.Time.unscaledTime + duration;
        Debug.Log($"[SHOP] {text}");
    }
    public void AddGold()
    {
        Gold++;
    }

    public void Next()
    {
        time.Shop1.SetActive(false);
        game1.SetActive(true);
        game2.SetActive(true);
        game3.SetActive(true);
        foreach (KeyValuePair<GameObject, Vector3> entry in originalPositions)
        {
            entry.Key.transform.position = entry.Value;
        }
        originalPositions.Clear();
        messageUntil = 0;
        DoubleClick.Countdown = false;
    }
    public void StartShop()
    {
        if (UseCards.Count > 0)
        {
            for (int i = UseCards.Count - 1; i > 0; i--)
            {
                int randomindex = Random.Range(0, i + 1);
                GameObject ideiglenes = UseCards[i];
                UseCards[i] = UseCards[randomindex];
                UseCards[randomindex] = ideiglenes;
            }
        }
        if (Cards.Count > 0)
        {
            for (int i = Cards.Count - 1; i > 0; i--)
            {
                int randomindex2 = Random.Range(0, i + 1);
                GameObject ideiglenes2 = Cards[i];
                Cards[i] = Cards[randomindex2];
                Cards[randomindex2] = ideiglenes2;
            }
        }
        StartCoroutine(Wait());
    }

    public IEnumerator Wait()
    {
        yield return new WaitForSeconds(1f);
        if (UseCards.Count > 0)
        {
            MoveToShop(UseCards[0], ShopPos1);
        }
        if (UseCards.Count > 1)
        {
            MoveToShop(UseCards[1], ShopPos2);
        }

        List<GameObject> availableCards = new List<GameObject>();
        foreach (GameObject cardGo in Cards)
        {
            if(cardGo != null)
            {
                ShopBuyCards shopCard = cardGo.GetComponent<ShopBuyCards>();

                if(shopCard != null && shopCard.cardStats != null)
                {
                    Card card = shopCard.cardStats.GetComponent<Card>();
                    if(card != null && card.locked)
                    {
                        availableCards.Add(cardGo);
                    }
                }
            }
        }

        if(availableCards.Count > 0)
        {
            MoveToShop(availableCards[0], ShopPos3);
        }
        if(availableCards.Count > 1)
        {
            MoveToShop(availableCards[1], ShopPos4);
        }
        if(availableCards.Count == 0)
        {
            ShowMessage("Nincs több megvehető kártya", 8f);
        }


        {
            foreach (GameObject card in Cards)
            {
                ShopCard shopType = card.GetComponent<ShopCard>();
                if (shopType != null) shopType.cardType = ShopCard.CardType.none;

                Image[] images = card.GetComponentsInChildren<Image>(true);
                foreach (Image img in images)
                {
                    if (img.gameObject.name == "Image")
                    {
                        img.gameObject.SetActive(false);
                    }
                }
            }
        }

        var num = Random.Range(1, 21);

        if (num == 1)
        {
            GameObject targetCard = availableCards.Count > 0 ? availableCards[0] : null;

            if (targetCard != null)
            {
                Image[] images = targetCard.GetComponentsInChildren<Image>(true);
                foreach (Image img in images)
                {
                    if (img.gameObject.name == "Image")
                    {
                        img.gameObject.SetActive(true);

                        Image Img2 = img.GetComponent<Image>();
                        Color tempColor1 = Color.purple;
                        tempColor1.a = 0.5f;
                        Color tempColor2 = Color.green;
                        tempColor2.a = 0.5f;
                        Color tempColor3 = Color.red;
                        tempColor3.a = 0.5f;

                        var num2 = Random.Range(1, 4);

                        ShopCard cardScript = targetCard.GetComponent<ShopCard>();

                        if (num2 == 1)
                        {
                            Img2.color = tempColor1;
                            if (cardScript != null) cardScript.cardType = ShopCard.CardType.Purple;
                        }
                        if (num2 == 2)
                        {
                            Img2.color = tempColor2;
                            if (cardScript != null) cardScript.cardType = ShopCard.CardType.Green;
                        }
                        if (num2 == 3)
                        {
                            Img2.color = tempColor3;
                            if (cardScript != null) cardScript.cardType = ShopCard.CardType.Red;
                        }
                    }
                }
            }
        }
    }

    void MoveToShop(GameObject card, GameObject target)
    {
        if (!originalPositions.ContainsKey(card))
        {
            originalPositions.Add(card, card.transform.position);
        }
        card.SetActive(true);
        card.transform.position = target.transform.position;
    }

    public void SaveData(Save data)
    {
        data.Gold = Gold;
    }

    public void LoadData(Save data)
    {
        Gold = data.Gold;
    }

}