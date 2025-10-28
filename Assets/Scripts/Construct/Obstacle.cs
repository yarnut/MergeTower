using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private string type;
    [SerializeField] private int softCost;
    [SerializeField] private int hardCost;
    [SerializeField] private Button removeButton;
    [SerializeField] private Text priceText;
    [SerializeField] private Sprite treeSprite;
    [SerializeField] private Sprite stoneSprite;
    [SerializeField] private Sprite softSprite;
    [SerializeField] private Sprite hardSprite;
    [SerializeField] private Vector3 treePos;
    [SerializeField] private Vector3 stonePos;
    [SerializeField] private Cage parentCage;
    [SerializeField] private bool sellForGold;
    [SerializeField] private IObstaclesController controller;
    

    public void SetType(string obstacleType)
    {
        type = obstacleType;
        int rand = UnityEngine.Random.Range(0, 2);
        if(rand == 1)
        {
            type = "stone";
        }
        if(type == "tree")
        {
            GetComponent<SpriteRenderer>().sprite = treeSprite;
            transform.localPosition = treePos;
        }
        else
        {
            GetComponent<SpriteRenderer>().sprite = stoneSprite;
            transform.localPosition = stonePos;
        }
        removeButton.gameObject.SetActive(false);
    }

    public Cage GetParentCage() => parentCage;

    public void SetController(IObstaclesController obstacleController)
    {
        controller = obstacleController;
    }

    public void SetCage(Cage cage)
    {
        parentCage = cage;
    }

    public void RemoveObstacle()
    {
        float price = softCost;
        if (!sellForGold)
        {
            price = hardCost;
        }
        controller.ProcessTheSale(sellForGold, this, price);
    }

    public void SwitchToConstruct()
    {
        removeButton.gameObject.SetActive(true);
        if(controller.GetSoftAmount() >= softCost)
        {
            sellForGold = true;
            removeButton.GetComponent<Image>().sprite = softSprite;
            removeButton.GetComponent<Image>().SetNativeSize();
            priceText.text = softCost.ToString();
        }
        else if(controller.GetSoftAmount() < softCost && controller.GetHardAmount() >= hardCost)
        {
            sellForGold = false;
            removeButton.GetComponent<Image>().sprite = hardSprite;
            removeButton.GetComponent<Image>().SetNativeSize();
            priceText.text = hardCost.ToString();
        }
        else
        {
            removeButton.gameObject.SetActive(false);
        }
    }

    public void SwitchToBattle()
    {
        removeButton.gameObject.SetActive(false);
    }
}
