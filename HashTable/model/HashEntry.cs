namespace Models
{
    // Generic hash entry for chaining
    public class HashEntry<TKey, TValue>
    {
        public TKey Key;
        public TValue Value;
        public HashEntry<TKey, TValue> Next; // For chaining

        public HashEntry(TKey key, TValue value)
        {
            Key = key;
            Value = value;
            Next = null;
        }
    }
}