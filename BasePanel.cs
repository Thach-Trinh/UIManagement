using UnityEngine;

namespace JellyFramework.UI
{
    public abstract class BasePanel<T> : MonoBehaviour, IPanel
    {
        [SerializeField] private T type;
        public T Type => type;
        public abstract void Show();
        public abstract void Hide();
    }
}

