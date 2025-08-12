using Unity.Entities;
using Unity.Jobs;
using Unity.Burst;
using Unity.Mathematics;
using UnityEngine;

namespace LODSystem
{
// LOD 상태를 런타임에 처리하는 Job
    [BurstCompile]
    public partial struct LODRuntimeJob : IJobEntity
    {
        public float3 cameraPosition;

        public void Execute(ref LODState lodState, in LODLevelsData lodLevelsData)
        {
            lodState.distance = Vector3.Distance(lodState.position, cameraPosition);

            // 거리에 따라 새 LOD 레벨 결정
            int newLODLevel = 0;
            if (lodState.distance > lodLevelsData.distanceThresholds.x)
            {
                newLODLevel = 1;
            }

            if (lodState.distance > lodLevelsData.distanceThresholds.y)
            {
                newLODLevel = 2;
            }

            // LOD 레벨이 변경되면 상태 업데이트
            if (newLODLevel != lodState.currentLODLevel)
            {
                lodState.currentLODLevel = newLODLevel;
            }
        }
    }

    // Job의 결과를 메인 스레드에서 처리하는 시스템
    public partial class LODRuntimeSystem : SystemBase
    {
        protected override void OnUpdate()
        {
            // 런타임 Job 스케줄링
            var job = new LODRuntimeJob
            {
                cameraPosition = Camera.main.transform.position
            };

            this.Dependency = job.ScheduleParallel(this.Dependency);

            Entities
                .WithAll<LodableComponentLink>()
                .ForEach((ref LODState lodState, in LodableComponentLink link) =>
                {
                    if (lodState.currentLODLevel != -1)
                    {
                        // LodableComponentLink를 통해 MonoBehaviour에 접근하여 메시 교체
                        link.lodAbleComponent.UpdateLodMesh(lodState.currentLODLevel);
                    }
                }).WithoutBurst().Run();
        }
    }
}