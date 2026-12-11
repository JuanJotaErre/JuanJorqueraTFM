public class EnemyRandom : EnemyController
{
    // Solo deambula: ignora al jugador (aunque le hace daño al tocarlo)
    protected override void LookForTarget()
    {
    }
}