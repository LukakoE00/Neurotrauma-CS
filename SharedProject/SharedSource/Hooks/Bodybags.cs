namespace Neurotrauma
{
    public static class Bodybags
    {
        public static object? DragFast(params object[] args)
        {
            var targets = (IEnumerable)args[3];

            Character? target = targets.OfType<Character>().LastOrDefault();
            if (target == null) return null;

            Character? dragger = target.SelectedBy;
            if (dragger == null) return null;

            HF.SetAffliction(dragger, "stretchers", 100);

            return null;
        }
    }
}