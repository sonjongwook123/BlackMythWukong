using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutSceneFuntions : MonoBehaviour
{
    
    // 오브젝트 움직임
    public IEnumerator ActorMoveEvent(Actor actor, float moveTime)
    {
        if (actor == null)
        {
               yield break;
        } 
    }
    
    // 카메라 움직임
    public IEnumerator CameraMoveEvent(Camera camera, List<CameraData> cameraData)
    {
        if (camera == null)
        {
            yield break;
        }
        

        for (int i = 0; i < cameraData.Count - 1; i++) // 카메라 이동
        {
            Vector3 startPos = cameraData[i].position;
            Vector3 endPos = cameraData[i + 1].position;
            Quaternion startRot = Quaternion.Euler(cameraData[i].rotation);
            Quaternion endRot = Quaternion.Euler(cameraData[i + 1].rotation);
            
            float timer = 0f;
            while (timer < cameraData[i].time)
            {
                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / cameraData[i].time);
               
                camera.transform.position = Vector3.Lerp(startPos, endPos, t);
                camera.transform.rotation = Quaternion.Lerp(startRot, endRot, t);
                yield return null;
            }
        }
    }
}
