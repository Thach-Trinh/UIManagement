using System;
using System.Collections.Generic;
using UnityEngine;

namespace JellyFramework.UI
{
    public class PanelContainer<TType> : MonoBehaviour where TType : BasePanel<TType>
    {
        [SerializeField] private BasePanel<TType>[] panels;
        private Stack<IPanel> panelStack = new Stack<IPanel>();

        public void ShowPanel(TType type)
        {
            BasePanel<TType> panel = GetPanel(type);
            if (panel != null)
            {
                panelStack.Push(panel);
                panel.Show();
            }
            else
                Debug.LogError($"Panel of type {type} not found!");
        }

        private BasePanel<TType> GetPanel(TType type) => Array.Find(panels, p => p.Type == type);

        private TPanel GetPanel<TPanel>(TType type) where TPanel : BasePanel<TType>
        {
            TPanel panel = GetPanel(type) as TPanel;
            if (panel != null)
                return panel;
            Debug.LogError($"Panel of type {type} is not of type {typeof(TPanel).Name}!");
            return null;
        }

        public void HidePanel()
        {
            if (panelStack.Count > 0)
            {
                IPanel panel = panelStack.Pop();
                panel.Hide();
            }
            else
                Debug.LogError("No panels to hide!");
        }
    }
}
