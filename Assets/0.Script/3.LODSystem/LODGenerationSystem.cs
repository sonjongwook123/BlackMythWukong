using System.Collections.Generic;
using System.Linq;
using Unity.Entities;
using Unity.Collections;
using Unity.Jobs;
using Unity.Burst;
using Unity.Mathematics;
using UnityEngine;
/*
namespace LODSystem
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class LODGenerationSystem : SystemBase
    {
        // C#에서 네이티브 코드로 변환할 때 사용되는 매니저
        private EntityCommandBufferSystem ecbSystem;
        private LODRegistrationManager lodRegistrationManager;

        protected override void OnCreate()
        {
            ecbSystem = World.GetOrCreateSystemManaged<EndInitializationEntityCommandBufferSystem>();
            lodRegistrationManager = new LODRegistrationManager();
        }

        protected override void OnUpdate()
        {
            if (!lodRegistrationManager.HasPendingObjects()) return;

            var ecb = ecbSystem.CreateCommandBuffer();

            // 등록 큐에 있는 오브젝트들을 하나씩 처리
            while (lodRegistrationManager.HasPendingObjects())
            {
                var lodableObject = lodRegistrationManager.DequeueObject();
                if (lodableObject == null) continue;

                // 엔티티 생성
                var entity = ecb.CreateEntity();

                // LOD 데이터 컴포넌트 추가
                ecb.AddComponent(entity, new LODState
                {
                    position = lodableObject.transform.position,
                    currentLODLevel = -1 // 초기값
                });
                ecb.AddComponent(entity, new LODLevelsData
                {
                    distanceThresholds = new float2(lodableObject.lod1DistanceThreshold,
                        lodableObject.lod2DistanceThreshold),
                    polygonRatios = new float2(lodableObject.lod1PolygonRatio, lodableObject.lod2PolygonRatio)
                });
                ecb.AddComponent(entity, new LodableComponentLink
                {
                    lodAbleComponent = lodableObject
                });

                // LOD 메시 생성
                //var originalMesh = lodableObject.lodMeshFilter.sharedMesh;
                var originalMesh = lodableObject.originalMesh;
                if (originalMesh == null) continue;

                lodableObject.lods = new List<Mesh>();
                lodableObject.lods.Add(originalMesh); // LOD 0

                Mesh lod1Mesh = SimplifyMesh(originalMesh, lodableObject.lod1PolygonRatio, lodableObject.gridSize);
                Mesh lod2Mesh = SimplifyMesh(originalMesh, lodableObject.lod2PolygonRatio, lodableObject.gridSize);

                lodableObject.lods.Add(lod1Mesh);
                lodableObject.lods.Add(lod2Mesh);
                // ===================================
            }
            ecbSystem.AddJobHandleForProducer(this.Dependency);
        }
        
        /* 메쉬 줄이기 잘됨, uv 개선 필요 버전
        private Mesh SimplifyMesh(Mesh original, float ratio, float baseGridSize)
        {
            Vector3[] oldVertices = original.vertices;
            Vector2[] oldUVs = original.uv;
            int[] oldTriangles = original.triangles;

            if (oldUVs == null || oldUVs.Length == 0)
            {
                Debug.LogWarning("UV 정보가 없는 메쉬입니다. 텍스처가 깨질 수 있습니다.");
                oldUVs = new Vector2[oldVertices.Length]; // Zero UV fallback
            }

            // 비율에 따른 그리드 크기
            float gridSize = baseGridSize * (1 - Mathf.Min(ratio, 0.999f));

            Dictionary<Vector3Int, int> cellToVertexIndex = new Dictionary<Vector3Int, int>();
            Dictionary<Vector3Int, List<Vector2>> cellToUVs = new Dictionary<Vector3Int, List<Vector2>>();
            Dictionary<Vector3Int, Vector3> cellToPosition = new Dictionary<Vector3Int, Vector3>();

            List<Vector3> newVertices = new List<Vector3>();
            List<Vector2> newUVs = new List<Vector2>();
            int[] oldToNew = new int[oldVertices.Length];

            // 1. 정점 병합
            for (int i = 0; i < oldVertices.Length; i++)
            {
                Vector3 v = oldVertices[i];
                Vector2 uv = oldUVs[i];

                Vector3Int cell = new Vector3Int(
                    Mathf.FloorToInt(v.x / gridSize),
                    Mathf.FloorToInt(v.y / gridSize),
                    Mathf.FloorToInt(v.z / gridSize)
                );

                if (!cellToVertexIndex.ContainsKey(cell))
                {
                    int newIndex = newVertices.Count;
                    cellToVertexIndex[cell] = newIndex;
                    cellToUVs[cell] = new List<Vector2>();
                    cellToPosition[cell] = Vector3.zero;
                    newVertices.Add(Vector3.zero); // Placeholder
                    newUVs.Add(Vector2.zero); // Placeholder
                }

                int idx = cellToVertexIndex[cell];
                cellToUVs[cell].Add(uv);
                cellToPosition[cell] += v;

                oldToNew[i] = idx;
            }

            // 2. 병합 위치/UV 확정
            foreach (var kvp in cellToVertexIndex)
            {
                var cell = kvp.Key;
                int index = kvp.Value;

                Vector3 avgPos = cellToPosition[cell] / cellToUVs[cell].Count;

                Vector2 weightedAvgUV = Vector2.zero;
                float totalWeight = 0f;
                float epsilon = 0.0001f; // 0으로 나누는 것을 방지하기 위한 작은 값

                // 해당 셀에 속한 모든 원본 정점을 순회하며 가중치 계산
                for (int i = 0; i < oldVertices.Length; i++)
                {
                    if (oldToNew[i] == index) // 현재 병합될 그룹에 속하는 정점인지 확인
                    {
                        float dist = Vector3.Distance(oldVertices[i], avgPos);
                        float weight = 1.0f / (dist + epsilon);

                        weightedAvgUV += oldUVs[i] * weight;
                        totalWeight += weight;
                    }
                }
    
                // 최종 가중 평균 UV 계산
                if (totalWeight > 0)
                {
                    weightedAvgUV /= totalWeight;
                }
    
                newVertices[index] = avgPos;
                newUVs[index] = weightedAvgUV;
            }

            // 3. 삼각형 재구성
            List<int> newTriangles = new List<int>();
            for (int i = 0; i < oldTriangles.Length; i += 3)
            {
                int a = oldToNew[oldTriangles[i]];
                int b = oldToNew[oldTriangles[i + 1]];
                int c = oldToNew[oldTriangles[i + 2]];

                if (a != b && b != c && c != a)
                {
                    newTriangles.Add(a);
                    newTriangles.Add(b);
                    newTriangles.Add(c);
                }
            }

            // 4. 새 메쉬 생성
            Mesh simplified = new Mesh();
            simplified.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            simplified.vertices = newVertices.ToArray();
            simplified.uv = newUVs.ToArray();
            simplified.triangles = newTriangles.ToArray();
            simplified.RecalculateNormals();
            simplified.RecalculateBounds();

            Debug.Log(
                $"[SimplifyMesh] 정점: {original.vertexCount} → {newVertices.Count}, 삼각형: {original.triangles.Length / 3} → {newTriangles.Count / 3}");

            return simplified;
        }
        */
        
        /* uv만 잘되는 버전
         private Mesh SimplifyMesh(Mesh original, float ratio, float baseGridSize)

        {

        Vector3[] oldVertices = original.vertices;

        Vector2[] oldUVs = original.uv;

        int[] oldTriangles = original.triangles;

        float gridSize = baseGridSize * (1 - Mathf.Min(ratio, 0.999f));

        if (oldUVs == null || oldUVs.Length == 0)

        {

        Debug.LogWarning("UV 정보가 없는 메쉬입니다. 텍스처가 제대로 안 보일 수 있습니다.");

        }



        // 복합 키를 사용하여 셀 위치와 UV를 함께 고려

        Dictionary<(Vector3Int, Vector2), int> cellAndUVToVertexIndex = new Dictionary<(Vector3Int, Vector2), int>();

        List<Vector3> newVertices = new List<Vector3>();

        List<Vector2> newUVs = new List<Vector2>();

        int[] oldToNew = new int[oldVertices.Length];



        // 1. 정점 병합 + UV 병합

        for (int i = 0; i < oldVertices.Length; i++)

        {

        Vector3 v = oldVertices[i];

        Vector2 uv = (i < oldUVs.Length) ? oldUVs[i] : Vector2.zero;



        // 정점 위치를 그리드 셀로 변환

        Vector3Int cell = new Vector3Int(

        Mathf.FloorToInt(v.x / gridSize),

        Mathf.FloorToInt(v.y / gridSize),

        Mathf.FloorToInt(v.z / gridSize)

        );



        // 그리드 셀과 UV 좌표를 복합 키로 사용

        var key = (cell, uv);



        if (!cellAndUVToVertexIndex.ContainsKey(key))

        {

        int newIndex = newVertices.Count;

        cellAndUVToVertexIndex[key] = newIndex;

        newVertices.Add(v);

        newUVs.Add(uv);



        oldToNew[i] = newIndex;

        }

        else

        {

        oldToNew[i] = cellAndUVToVertexIndex[key];

        }

        }



        // 2. 삼각형 재구성

        List<int> newTriangles = new List<int>();

        for (int i = 0; i < oldTriangles.Length; i += 3)

        {

        int a = oldToNew[oldTriangles[i]];

        int b = oldToNew[oldTriangles[i + 1]];

        int c = oldToNew[oldTriangles[i + 2]];



        // 동일 정점 삼각형 제거

        if (a != b && b != c && c != a)

        {

        newTriangles.Add(a);

        newTriangles.Add(b);

        newTriangles.Add(c);

        }

        }



        // 3. 새로운 메쉬 생성

        Mesh simplified = new Mesh();

        simplified.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; // 큰 메쉬 대응



        simplified.vertices = newVertices.ToArray();

        simplified.uv = newUVs.ToArray();

        simplified.triangles = newTriangles.ToArray();

        simplified.RecalculateNormals();

        simplified.RecalculateBounds();



        Debug.Log($"[완료] 정점: {original.vertexCount} → {newVertices.Count}, 삼각형: {original.triangles.Length / 3} → {newTriangles.Count / 3}");

        return simplified;

        } //***
        private Mesh SimplifyMesh(Mesh original, float ratio, float baseGridSize)
        {
            Vector3[] oldVertices = original.vertices;
            Vector2[] oldUVs = original.uv;
            int[] oldTriangles = original.triangles;

            if (oldUVs == null || oldUVs.Length == 0)
            {
                Debug.LogWarning("UV 정보가 없는 메쉬입니다. 텍스처가 깨질 수 있습니다.");
                oldUVs = new Vector2[oldVertices.Length]; // Zero UV fallback
            }

            // 비율에 따른 그리드 크기
            float gridSize = baseGridSize * (1 - Mathf.Min(ratio, 0.999f));

            // 복합 키를 사용하여 셀 위치와 UV를 함께 고려 (두 번째 코드 방식)
            Dictionary<(Vector3Int, Vector2), int> cellAndUVToVertexIndex = new Dictionary<(Vector3Int, Vector2), int>();
            Dictionary<Vector3Int, Vector3> cellToPosition = new Dictionary<Vector3Int, Vector3>();
            Dictionary<Vector3Int, int> cellToCount = new Dictionary<Vector3Int, int>(); // 셀별 정점 수 카운트
            List<Vector3> newVertices = new List<Vector3>();
            List<Vector2> newUVs = new List<Vector2>();
            int[] oldToNew = new int[oldVertices.Length];

            // 1. 정점 병합 및 UV 처리
            for (int i = 0; i < oldVertices.Length; i++)
            {
                Vector3 v = oldVertices[i];
                Vector2 uv = oldUVs[i];

                Vector3Int cell = new Vector3Int(
                    Mathf.FloorToInt(v.x / gridSize),
                    Mathf.FloorToInt(v.y / gridSize),
                    Mathf.FloorToInt(v.z / gridSize)
                );

                var key = (cell, uv);

                if (!cellAndUVToVertexIndex.ContainsKey(key))
                {
                    int newIndex = newVertices.Count;
                    cellAndUVToVertexIndex[key] = newIndex;
                    newVertices.Add(Vector3.zero); // Placeholder (평균 위치는 나중에 계산)
                    newUVs.Add(uv); // 원본 UV 보존 (두 번째 코드 방식)
                    oldToNew[i] = newIndex;

                    // 셀별 위치 합산 및 카운트 초기화
                    if (!cellToPosition.ContainsKey(cell))
                    {
                        cellToPosition[cell] = Vector3.zero;
                        cellToCount[cell] = 0;
                    }
                }
                else
                {
                    oldToNew[i] = cellAndUVToVertexIndex[key];
                }

                // 위치 합산 및 카운트 증가
                cellToPosition[cell] += v;
                cellToCount[cell]++;
            }

            // 2. 병합 위치 확정
            foreach (var kvp in cellAndUVToVertexIndex)
            {
                var cell = kvp.Key.Item1;
                int index = kvp.Value;

                // 셀 내 모든 정점의 평균 위치 계산 (첫 번째 코드 방식)
                Vector3 avgPos = cellToPosition[cell] / cellToCount[cell];
                newVertices[index] = avgPos;
            }

            // 3. 삼각형 재구성 (첫 번째 코드 방식)
            List<int> newTriangles = new List<int>();
            for (int i = 0; i < oldTriangles.Length; i += 3)
            {
                int a = oldToNew[oldTriangles[i]];
                int b = oldToNew[oldTriangles[i + 1]];
                int c = oldToNew[oldTriangles[i + 2]];

                if (a != b && b != c && c != a)
                {
                    newTriangles.Add(a);
                    newTriangles.Add(b);
                    newTriangles.Add(c);
                }
            }

            // 4. 새 메쉬 생성 (첫 번째 코드 방식)
            Mesh simplified = new Mesh();
            simplified.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            simplified.vertices = newVertices.ToArray();
            simplified.uv = newUVs.ToArray();
            simplified.triangles = newTriangles.ToArray();
            simplified.RecalculateNormals();
            simplified.RecalculateTangents();
            simplified.RecalculateBounds();

            Debug.Log(
                $"[SimplifyMesh] 정점: {original.vertexCount} → {newVertices.Count}, 삼각형: {original.triangles.Length / 3} → {newTriangles.Count / 3}");

            return simplified;
        }
    }
}
*/

namespace LODSystem
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class LODGenerationSystem : SystemBase
    {
        private EntityCommandBufferSystem ecbSystem;
        private LODRegistrationManager lodRegistrationManager;

        protected override void OnCreate()
        {
            ecbSystem = World.GetOrCreateSystemManaged<EndInitializationEntityCommandBufferSystem>();
            lodRegistrationManager = new LODRegistrationManager();
        }

        protected override void OnUpdate()
        {
            if (!lodRegistrationManager.HasPendingObjects()) return;

            var ecb = ecbSystem.CreateCommandBuffer();

            while (lodRegistrationManager.HasPendingObjects())
            {
                var lodableObject = lodRegistrationManager.DequeueObject();
                if (lodableObject == null) continue;

                var entity = ecb.CreateEntity();

                ecb.AddComponent(entity, new LODState
                {
                    position = lodableObject.transform.position,
                    currentLODLevel = -1
                });
                ecb.AddComponent(entity, new LODLevelsData
                {
                    distanceThresholds = new float2(lodableObject.lod1DistanceThreshold,
                        lodableObject.lod2DistanceThreshold),
                    polygonRatios = new float2(lodableObject.lod1PolygonRatio, lodableObject.lod2PolygonRatio)
                });
                ecb.AddComponent(entity, new LodableComponentLink
                {
                    lodAbleComponent = lodableObject
                });

                var originalMesh = lodableObject.originalMesh;
                if (originalMesh == null) continue;

                lodableObject.lods = new List<Mesh>();
                lodableObject.lods.Add(originalMesh); // LOD 0

                Mesh lod1Mesh = SimplifyMesh(originalMesh, lodableObject.lod1PolygonRatio, lodableObject.gridSize);
                Mesh lod2Mesh = SimplifyMesh(originalMesh, lodableObject.lod2PolygonRatio, lodableObject.gridSize);

                lodableObject.lods.Add(lod1Mesh);
                lodableObject.lods.Add(lod2Mesh);
            }
            ecbSystem.AddJobHandleForProducer(this.Dependency);
        }

        private Mesh SimplifyMesh(Mesh original, float ratio, float baseGridSize)
        {
            Vector3[] oldVertices = original.vertices;
            Vector2[] oldUVs = original.uv;
            int[] oldTriangles = original.triangles;
            BoneWeight[] oldBoneWeights = original.boneWeights;

            if (oldUVs == null || oldUVs.Length == 0)
            {
                Debug.LogWarning("UV 정보가 없는 메쉬입니다. 텍스처가 깨질 수 있습니다.");
                oldUVs = new Vector2[oldVertices.Length];
            }

            float gridSize = baseGridSize * (1 - Mathf.Min(ratio, 0.999f));

            Dictionary<(Vector3Int, Vector2), int> cellAndUVToVertexIndex = new Dictionary<(Vector3Int, Vector2), int>();
            Dictionary<Vector3Int, Vector3> cellToPosition = new Dictionary<Vector3Int, Vector3>();
            Dictionary<Vector3Int, int> cellToCount = new Dictionary<Vector3Int, int>();
            
            // BoneWeight 정보를 저장할 임시 딕셔너리
            Dictionary<Vector3Int, List<BoneWeight>> cellToBoneWeights = new Dictionary<Vector3Int, List<BoneWeight>>();
            
            List<Vector3> newVertices = new List<Vector3>();
            List<Vector2> newUVs = new List<Vector2>();
            List<BoneWeight> newBoneWeights = new List<BoneWeight>();
            int[] oldToNew = new int[oldVertices.Length];

            // 1. 정점 병합, UV, 그리고 BoneWeight 처리
            for (int i = 0; i < oldVertices.Length; i++)
            {
                Vector3 v = oldVertices[i];
                Vector2 uv = oldUVs[i];

                Vector3Int cell = new Vector3Int(
                    Mathf.FloorToInt(v.x / gridSize),
                    Mathf.FloorToInt(v.y / gridSize),
                    Mathf.FloorToInt(v.z / gridSize)
                );

                var key = (cell, uv);

                if (!cellAndUVToVertexIndex.ContainsKey(key))
                {
                    int newIndex = newVertices.Count;
                    cellAndUVToVertexIndex[key] = newIndex;
                    newVertices.Add(Vector3.zero); // Placeholder
                    newUVs.Add(uv); 
                    oldToNew[i] = newIndex;

                    if (!cellToPosition.ContainsKey(cell))
                    {
                        cellToPosition[cell] = Vector3.zero;
                        cellToCount[cell] = 0;
                        cellToBoneWeights[cell] = new List<BoneWeight>();
                    }
                }
                else
                {
                    oldToNew[i] = cellAndUVToVertexIndex[key];
                }

                cellToPosition[cell] += v;
                cellToCount[cell]++;
                if(i < oldBoneWeights.Length) cellToBoneWeights[cell].Add(oldBoneWeights[i]);
            }

            // 2. 병합 위치와 BoneWeight 확정
            foreach (var kvp in cellAndUVToVertexIndex)
            {
                var cell = kvp.Key.Item1;
                int index = kvp.Value;
                Vector3 avgPos = cellToPosition[cell] / cellToCount[cell];
                newVertices[index] = avgPos;

                // BoneWeight 평균 계산
                BoneWeight avgBoneWeight = new BoneWeight();
                if (cellToBoneWeights.ContainsKey(cell) && cellToBoneWeights[cell].Any())
                {
                    var weightsInCell = cellToBoneWeights[cell];
                    var boneWeightsSum = new Dictionary<int, float>();

                    foreach(var bw in weightsInCell)
                    {
                        if(bw.weight0 > 0) boneWeightsSum[bw.boneIndex0] = boneWeightsSum.GetValueOrDefault(bw.boneIndex0) + bw.weight0;
                        if(bw.weight1 > 0) boneWeightsSum[bw.boneIndex1] = boneWeightsSum.GetValueOrDefault(bw.boneIndex1) + bw.weight1;
                        if(bw.weight2 > 0) boneWeightsSum[bw.boneIndex2] = boneWeightsSum.GetValueOrDefault(bw.boneIndex2) + bw.weight2;
                        if(bw.weight3 > 0) boneWeightsSum[bw.boneIndex3] = boneWeightsSum.GetValueOrDefault(bw.boneIndex3) + bw.weight3;
                    }

                    var sortedWeights = boneWeightsSum.OrderByDescending(w => w.Value).ToList();
                    float totalWeight = 0f;

                    if (sortedWeights.Count > 0) { avgBoneWeight.boneIndex0 = sortedWeights[0].Key; avgBoneWeight.weight0 = sortedWeights[0].Value; totalWeight += avgBoneWeight.weight0; }
                    if (sortedWeights.Count > 1) { avgBoneWeight.boneIndex1 = sortedWeights[1].Key; avgBoneWeight.weight1 = sortedWeights[1].Value; totalWeight += avgBoneWeight.weight1; }
                    if (sortedWeights.Count > 2) { avgBoneWeight.boneIndex2 = sortedWeights[2].Key; avgBoneWeight.weight2 = sortedWeights[2].Value; totalWeight += avgBoneWeight.weight2; }
                    if (sortedWeights.Count > 3) { avgBoneWeight.boneIndex3 = sortedWeights[3].Key; avgBoneWeight.weight3 = sortedWeights[3].Value; totalWeight += avgBoneWeight.weight3; }

                    // 가중치 정규화
                    if(totalWeight > 0)
                    {
                        avgBoneWeight.weight0 /= totalWeight;
                        avgBoneWeight.weight1 /= totalWeight;
                        avgBoneWeight.weight2 /= totalWeight;
                        avgBoneWeight.weight3 /= totalWeight;
                    }
                }
                newBoneWeights.Add(avgBoneWeight);
            }

            // 3. 삼각형 재구성
            List<int> newTriangles = new List<int>();
            for (int i = 0; i < oldTriangles.Length; i += 3)
            {
                int a = oldToNew[oldTriangles[i]];
                int b = oldToNew[oldTriangles[i + 1]];
                int c = oldToNew[oldTriangles[i + 2]];

                if (a != b && b != c && c != a)
                {
                    newTriangles.Add(a);
                    newTriangles.Add(b);
                    newTriangles.Add(c);
                }
            }

            // 4. 새 메쉬 생성
            Mesh simplified = new Mesh();
            simplified.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            simplified.vertices = newVertices.ToArray();
            simplified.uv = newUVs.ToArray();
            simplified.triangles = newTriangles.ToArray();
            simplified.boneWeights = newBoneWeights.ToArray();
            simplified.bindposes = original.bindposes; // bindposes는 그대로 복사
            simplified.RecalculateNormals();
            simplified.RecalculateTangents();
            simplified.RecalculateBounds();

            //Debug.Log($"[SimplifyMesh] 정점: {original.vertexCount} → {newVertices.Count}, 삼각형: {original.triangles.Length / 3} → {newTriangles.Count / 3}");

            return simplified;
        }
    }
}


