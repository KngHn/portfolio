using R3;
using UnityEngine;
using UnityEngine.UI;

public class CraftingWindowLevelSelect : MonoBehaviour
{
    public GameObject grid;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < grid.transform.childCount; i++)
        {
            Button button = grid.transform.GetChild(i).GetComponent<Button>();
            FToolbarButton toolbarButton = button.GetComponent<FToolbarButton>();

            if (i > 0)
            {
                button.GetComponentInChildren<TextMesh>().text = i.ToString();
                toolbarButton.onDeselect.Invoke();
            }
            else
            {
                toolbarButton.onSelect.Invoke();
            }

            button.tag = i.ToString();
            button.OnClickAsObservable().Subscribe(_ =>
            {

            }).AddTo(this);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }


}
