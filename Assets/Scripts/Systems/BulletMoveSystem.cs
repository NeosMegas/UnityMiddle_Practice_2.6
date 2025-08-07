using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

internal class BulletMoveSystem : ComponentSystem
{
    private EntityQuery moveQuery;
    //private EntityManager entityManager;

    protected override void OnCreate()
    {
        moveQuery = GetEntityQuery(ComponentType.ReadOnly<BulletData>(), ComponentType.ReadOnly<InputData>(), ComponentType.ReadOnly<MoveData>(), ComponentType.ReadOnly<Transform>());
        //entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
    }

    protected override void OnUpdate()
    {
        Entities.With(moveQuery).ForEach(
            (Entity entity, Transform transform, ref BulletData bulletData, ref InputData inputData, ref MoveData move) =>
            {
                bulletData.CurrentLifeTime += Time.DeltaTime;
                Vector3 pos = transform.position;
                //Vector3 positionChange = new Vector3(bulletData.MoveDirection.x * move.Speed * move.SpeedMultiplier, 0, bulletData.MoveDirection.y * move.Speed * move.SpeedMultiplier);
                Vector3 positionChange = new Vector3(inputData.Move.x * move.Speed * move.SpeedMultiplier, 0, inputData.Move.y * move.Speed * move.SpeedMultiplier);
                pos += positionChange;
                transform.position = pos;
                if (bulletData.CurrentLifeTime > bulletData.LifeTime)
                {
                    //entityManager.DestroyEntity(entity);
                }
            }
            );
    }
}
