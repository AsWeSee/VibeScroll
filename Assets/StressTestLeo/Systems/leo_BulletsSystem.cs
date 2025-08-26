using Leopotam.EcsLite;

namespace Client
{
    sealed class leo_BulletSystem : IEcsInitSystem, IEcsRunSystem
    {

        EcsFilter _filter;
        EcsPool<leo_Bullet> _bulletsPool;


        int counter = 0;
        public void Init(IEcsSystems systems)
        {

            EcsWorld world = systems.GetWorld();
            _filter = world.Filter<leo_Bullet>().End();

            _bulletsPool = world.GetPool<leo_Bullet>();

        }
        public void Run(IEcsSystems systems)
        {
            foreach (int entity in _filter)
            {
                ref leo_Bullet bullet = ref _bulletsPool.Get(entity);
                bullet.position = bullet.position + bullet.direction * bullet.speed;
                bullet.transform.position = bullet.position;
            }
            counter++;
        }
    }
}