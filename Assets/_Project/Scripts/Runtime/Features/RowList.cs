using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    /// <summary>
    /// 行のプレハブを、データの数だけ並べる。
    /// UiMenu は前に選んでいた項目を名前で探すので、行には番号の付いた名前を付ける。
    /// </summary>
    internal static class RowList
    {
        /// <summary>行を増減して、ちょうど count 行にする。残る行は作り直さない。</summary>
        public static void Resize<TRow>(List<TRow> rows, int count, TRow prefab, Transform content)
            where TRow : Component
        {
            while (rows.Count < count)
            {
                TRow row = Object.Instantiate(prefab, content);
                row.name = $"{prefab.name} {rows.Count + 1}";
                rows.Add(row);
            }

            for (int index = rows.Count - 1; index >= count; index--)
            {
                Object.Destroy(rows[index].gameObject);
                rows.RemoveAt(index);
            }
        }
    }
}
