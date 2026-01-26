namespace Project.Features.CubeModule
{
    public class CubeFactory
    {
        private readonly CubePool _pool;

        public CubeFactory(CubePool pool)
        {
            _pool = pool;
        }

        public CubeContext Create()
        {
            var cube = _pool.Spawn();
            return cube;
        }
    }
}