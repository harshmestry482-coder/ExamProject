// Deer can be hunted: the wolf freezes it, then kills it (death animation, then deactivated).
public class Deer : Prey
{
    public void MarkAsHunted()
    {
        ChangeState(new StillState());
    }

    public void Die()
    {
        ChangeState(new DyingState());
    }
}
