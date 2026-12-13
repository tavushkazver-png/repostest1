using System;
using System.Collections.Generic;

namespace BlendIn.Utilities
{
    /// <summary>
    /// Deterministic shuffling and sampling helpers built on a caller-supplied seed,
    /// so generation logic (mission sets, map votes, event picks) is reproducible
    /// in tests and replays.
    /// </summary>
    public static class SeededRandom
    {
        /// <summary>Returns <paramref name="count"/> distinct items picked from <paramref name="source"/>.</summary>
        /// <exception cref="ArgumentException">count exceeds the number of source items.</exception>
        public static List<T> PickDistinct<T>(IReadOnlyList<T> source, int count, int seed)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            if (count > source.Count)
                throw new ArgumentException(
                    $"Requested {count} items from a list of {source.Count}.", nameof(count));

            Random random = new Random(seed);
            List<T> pool = new List<T>(source);
            List<T> picked = new List<T>(count);
            for (int i = 0; i < count; i++)
            {
                int index = random.Next(pool.Count);
                picked.Add(pool[index]);
                pool.RemoveAt(index);
            }
            return picked;
        }

        /// <summary>Returns one element chosen with the given seed.</summary>
        public static T Choose<T>(IReadOnlyList<T> source, int seed)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (source.Count == 0)
                throw new ArgumentException("Source list is empty.", nameof(source));
            return source[new Random(seed).Next(source.Count)];
        }

        /// <summary>Fisher–Yates shuffle returning a new list; the source is untouched.</summary>
        public static List<T> Shuffled<T>(IReadOnlyList<T> source, int seed)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            List<T> list = new List<T>(source);
            Random random = new Random(seed);
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
            return list;
        }
    }
}
