namespace CombinationGenerator.Models
{
    public class PermutationState
    {
        public int N { get; set; }
        public long TotalPermutations { get; set; }
        public long CurrentIndex { get; set; }
        public int[] CurrentArray { get; set; }
        public bool IsInitialized { get; set; }
    }
}