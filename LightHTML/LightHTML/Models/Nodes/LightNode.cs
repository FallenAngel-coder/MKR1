namespace LightHTML.Models.Nodes
{
    // Базовий абстрактний клас для всіх вузлів розмітки
    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }

        // Хуки життєвого циклу
        public virtual void OnCreated()
        {
            // Базовий хук: викликається при створенні вузла
        }

        public virtual void OnInserted()
        {
            // Базовий хук: викликається при вставці вузла в батьківський елемент
        }

        public virtual void OnRemoved()
        {
            // Базовий хук: викликається при видаленні вузла з батьківського елемента
        }

        public virtual void OnStylesApplied()
        {
            // Базовий хук: викликається при застосуванні стилів
        }

        public virtual void OnClassListApplied()
        {
            // Базовий хук: викликається при застосуванні CSS класів
        }

        public virtual void OnTextRendered()
        {
            // Базовий хук: викликається при рендерингу тексту
        }
    }
}