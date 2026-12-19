using UnityEngine;

public class GardenManager : MonoBehaviour
{
    public int seedsNeeded = 5;
    public Transform heartTree;
    public GameObject reward;
    public Font font;

    Vector3 treeFullSize;

    void Start()
    {
        Seed.collected = 0;
        treeFullSize = heartTree.localScale;
        reward.SetActive(false);
    }

    void Update()
    {
        float progress = (float)Seed.collected / seedsNeeded;
        Vector3 target = treeFullSize * (0.2f + 0.8f * progress);
        heartTree.localScale = Vector3.Lerp(heartTree.localScale, target, 2f * Time.deltaTime);

        if (Seed.collected >= seedsNeeded)
        {
            reward.SetActive(true);
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 28;
        if (font != null) style.font = font;
        style.normal.textColor = new Color(1f, 0.95f, 0.8f);

        string line1 = "Seeds: " + Seed.collected + " / " + seedsNeeded;
        string line2 = "The garden is awake.";
        bool done = Seed.collected >= seedsNeeded;

        Vector2 size = style.CalcSize(new GUIContent(done ? line2 : line1));
        float boxHeight = done ? 90 : 50;

        GUI.color = new Color(0, 0, 0, 0.65f);
        GUI.DrawTexture(new Rect(10, 15, size.x + 20, boxHeight), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Label(new Rect(20, 20, 800, 40), line1, style);
        if (done) GUI.Label(new Rect(20, 60, 800, 40), line2, style);
    }
}