using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace LODSystem
{
    public struct LODState : IComponentData
    {
        public float3 position;
        public float distance;
        public int currentLODLevel;
    }

    public struct LODLevelsData : IComponentData
    {
        public float2 distanceThresholds;
        public float2 polygonRatios;
    }

    public class LodableComponentLink : IComponentData
    {
        public LodAbleComponent lodAbleComponent;
    }
}
