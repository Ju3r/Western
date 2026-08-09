public class BulletSpawner : Spawner<Bullet>
{
    protected override void Subscription(Bullet bullet)
    {
        bullet.Released += Release;
    }

    protected override void Unsubscription(Bullet bullet)
    {
        bullet.Released -= Release;
    }
}