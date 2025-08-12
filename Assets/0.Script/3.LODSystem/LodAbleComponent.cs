using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;

namespace LODSystem
{
    public class LodAbleComponent : MonoBehaviour
    {
        // LOD 전환 거리
        public float lod1DistanceThreshold = 30f;
        public float lod2DistanceThreshold = 60f;

        // LOD1, LOD2의 폴리곤 비율 (원본 대비)
        [Range(0.01f, 1f)] public float lod1PolygonRatio = 0.5f;
        [Range(0.01f, 1f)] public float lod2PolygonRatio = 0.25f;

        public SkinnedMeshRenderer skinnedMeshRenderer;
        public MeshFilter lodMeshFilter;
        
        // 이 컴포넌트가 DOTS에 등록되었는지 여부
        public bool IsRegistered { get; private set; }
        
        [Range(0.1f, 10.0f)]
        public float gridSize = 0.5f; // 그리드 크기 (크게 할수록 단순화 강도 높음)

        [HideInInspector] public List<Mesh> lods;
        [HideInInspector] public Mesh originalMesh;

        void Start()
        {
            if (skinnedMeshRenderer != null)
            {
                originalMesh = skinnedMeshRenderer.sharedMesh;
            }
            else
            {
                // SkinnedMeshRenderer가 없으면 MeshFilter를 사용
                if (lodMeshFilter != null)
                {
                    originalMesh = lodMeshFilter.sharedMesh;
                }
                else
                {
                    Debug.LogError("No SkinnedMeshRenderer or MeshFilter found on this GameObject.");
                    return;
                }
            }
            
            // DOTS 시스템에 등록 요청
            if (!IsRegistered)
            {
                LODRegistrationManager.Instance.AddObjectToQueue(this);
                IsRegistered = true;
            }
        }

        // DOTS 시스템이 메시를 업데이트할 때 호출
        public void UpdateLodMesh(int lodLevel)
        {
            if (lods != null && lodLevel >= 0 && lodLevel < lods.Count)
            {
                if (skinnedMeshRenderer != null)
                {
                    if (skinnedMeshRenderer.sharedMesh != lods[lodLevel])
                    {
                        skinnedMeshRenderer.sharedMesh = lods[lodLevel];
                    }
                }
                else if (lodMeshFilter != null)
                {
                    if (lodMeshFilter.sharedMesh != lods[lodLevel])
                    {
                        lodMeshFilter.sharedMesh = lods[lodLevel];
                    }
                }
            }
        }
    }
}