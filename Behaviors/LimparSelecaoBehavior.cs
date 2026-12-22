

namespace AplicativoDeTarefas.Behaviors
{
    public sealed class LimparSelecaoBehavior : Behavior<CollectionView>
    {
        private CollectionView? _collectionView;
        protected override void OnAttachedTo(CollectionView bindable)
        {
            base.OnAttachedTo(bindable);
            _collectionView = bindable;
            bindable.SelectionChanged += OnSelectionChanged;
        }
        protected override void OnDetachingFrom(CollectionView bindable)
        {
            bindable.SelectionChanged -= OnSelectionChanged;
            _collectionView = null;
            base.OnDetachingFrom(bindable);
        }
        private async void OnSelectionChanged(object? sender,SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0 || _collectionView is null)
                return;
            await Task.Delay(80);
            _collectionView.SelectedItem = null;
        }
    }
}
