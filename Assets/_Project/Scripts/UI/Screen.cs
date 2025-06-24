using UnityEngine;

public abstract class Screen : MonoBehaviour
{
    public virtual void Show()
    {
        gameObject.SetActive(true);
        // Логика для анимации появления
    }

    public virtual void Hide()
    {
        gameObject.SetActive(false);
        // Логика для анимации исчезновения
    }
}