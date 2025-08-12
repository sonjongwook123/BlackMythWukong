using System.Collections.Generic;

namespace LODSystem
{
    public class LODRegistrationManager
    {
        public static LODRegistrationManager Instance { get; private set; }

        private readonly Queue<LodAbleComponent> registrationQueue = new Queue<LodAbleComponent>();

        public LODRegistrationManager()
        {
            Instance = this;
        }

        public void AddObjectToQueue(LodAbleComponent lodObject)
        {
            registrationQueue.Enqueue(lodObject);
        }

        public bool HasPendingObjects()
        {
            return registrationQueue.Count > 0;
        }

        public LodAbleComponent DequeueObject()
        {
            return registrationQueue.Dequeue();
        }
    }
}