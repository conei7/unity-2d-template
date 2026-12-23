using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>行のプレハブを、データの数だけ並べる。</summary>
    internal static class RowList
    {
        /// <summary>行を増減して、ちょうど count 行にする。残る行は作り直さない。</summary>
        public static void Resize<TRow>(List<TRow> rows, int count, TRow prefab, Transform content)
            where TRow : Component
        {
            while (rows.Count < count)
            {
                rows.Add(Object.Instantiate(prefab, content));
            }

            for (int index = rows.Count - 1; index >= count; index--)
            {
                Object.Destroy(rows[index].gameObject);
                rows.RemoveAt(index);
            }
        }
    }
}
