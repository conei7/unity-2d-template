using System.Collections.Generic;
using UnityEngine;

namespace Unity2DTemplate.Features
{
    [CreateAssetMenu(fileName = "StatisticsCatalog", menuName = "Unity 2D Template/Statistics Catalog")]
    public sealed class StatisticsCatalog : ScriptableObject
    {
        [SerializeField] private List<StatisticDefinition> definitions =
            new List<StatisticDefinition>();

        public IReadOnlyList<StatisticDefinition> Definitions => definitions;

        public StatisticDefinition Find(string id)
        {
            return definitions.Find(definition => definition.id == id);
        }
    }
}
