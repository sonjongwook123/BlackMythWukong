using UnityEngine;
namespace LODSystem
{
    public interface ILodAble
    {
        void RegisterWithLODSystem();
        void UpdateLodMesh(Mesh newMesh);
    }
}