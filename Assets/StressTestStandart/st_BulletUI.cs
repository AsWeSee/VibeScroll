using TMPro;
using UnityEngine;

public class st_BulletUI : MonoBehaviour
{

    public TMP_Text bulletCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bulletCount.text = st_BulletBehavior.counter.ToString();
    }
}
