using System;

namespace Models
{
    public class HashMap<TKey, TValue>
    {
        private int capacity;
        private int size;

        private HashEntry<TKey, TValue>[] buckets; // Single bucket array
        private bool useChaining; // True: chaining, False: open addressing

        public HashMap(int capacity = 1024, bool useChaining = true)
        {
            this.capacity = capacity;
            this.size = 0;
            this.useChaining = useChaining;
            buckets = new HashEntry<TKey, TValue>[capacity];
        }

        private int Hash(TKey key)
        {
            return Math.Abs(key.GetHashCode()) % capacity;
        }

        // ---------------- PUT ----------------
        public void Put(TKey key, TValue value)
        {
            if (useChaining)
                PutChaining(key, value);
            else
                PutOpenAddressing(key, value);
        }

        // Chaining collision handling
        private void PutChaining(TKey key, TValue value)
        {
            int index = Hash(key);
            var head = buckets[index];

            // Traverse chain
            while (head != null)
            {
                if (head.Key.Equals(key))
                {
                    head.Value = value; // Update
                    return;
                }
                head = head.Next;
            }

            // Insert new entry at bucket head
            var newEntry = new HashEntry<TKey, TValue>(key, value);
            newEntry.Next = buckets[index];
            buckets[index] = newEntry;
            size++;
        }

        // Open Addressing (linear probing)
        private void PutOpenAddressing(TKey key, TValue value)
        {
            int index = Hash(key);
            int startIndex = index;

            while (buckets[index] != null && !buckets[index].Key.Equals(key))
            {
                index = (index + 1) % capacity;
                if (index == startIndex)
                    throw new Exception("HashMap is full");
            }

            if (buckets[index] == null)
            {
                buckets[index] = new HashEntry<TKey, TValue>(key, value);
                size++;
            }
            else
            {
                buckets[index].Value = value; // Update
            }
        }

        // ---------------- GET ----------------
        public TValue Get(TKey key)
        {
            if (useChaining)
                return GetChaining(key);
            else
                return GetOpenAddressing(key);
        }

        private TValue GetChaining(TKey key)
        {
            int index = Hash(key);
            var head = buckets[index];

            while (head != null)
            {
                if (head.Key.Equals(key))
                    return head.Value;
                head = head.Next;
            }
            return default(TValue);
        }

        private TValue GetOpenAddressing(TKey key)
        {
            int index = Hash(key);
            int startIndex = index;

            while (buckets[index] != null)
            {
                if (buckets[index].Key.Equals(key))
                    return buckets[index].Value;

                index = (index + 1) % capacity;
                if (index == startIndex) break;
            }
            return default(TValue);
        }

        // ---------------- REMOVE ----------------
        public void Remove(TKey key)
        {
            if (useChaining)
                RemoveChaining(key);
            else
                RemoveOpenAddressing(key);
        }

        private void RemoveChaining(TKey key)
        {
            int index = Hash(key);
            var head = buckets[index];
            HashEntry<TKey, TValue> prev = null;

            while (head != null)
            {
                if (head.Key.Equals(key))
                {
                    if (prev == null)
                        buckets[index] = head.Next;
                    else
                        prev.Next = head.Next;
                    size--;
                    return;
                }
                prev = head;
                head = head.Next;
            }
        }

        private void RemoveOpenAddressing(TKey key)
        {
            int index = Hash(key);
            int startIndex = index;

            while (buckets[index] != null)
            {
                if (buckets[index].Key.Equals(key))
                {
                    buckets[index] = null;
                    size--;
                    // Rehash subsequent cluster
                    index = (index + 1) % capacity;
                    while (buckets[index] != null)
                    {
                        var entry = buckets[index];
                        buckets[index] = null;
                        size--;
                        PutOpenAddressing(entry.Key, entry.Value);
                        index = (index + 1) % capacity;
                    }
                    return;
                }

                index = (index + 1) % capacity;
                if (index == startIndex) break;
            }
        }

        public int Size()
        {
            return size;
        }
    }
}