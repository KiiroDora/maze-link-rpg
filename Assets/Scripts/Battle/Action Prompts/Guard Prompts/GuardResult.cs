public class GuardResult
{
    public int perfect;
    public int good;
    public int miss;

    public bool IsCompleteMiss()  // bool to detect a complete fail, in which case full damage is taken
    {
        return perfect + good == 0;
    }

    public bool IsCompletePerfect()  // bool to detect perfect guard (no damage)
    {
        return good + miss == 0;
    }

    public float GetDamageMultiplier()
    {
        if (IsCompleteMiss())  // if missed guard entirely, take full damage
        { 
            return 1;
        }

        if (IsCompletePerfect())  // perfect guard == no damage
        {
            return 0;
        }

        float score = perfect * 1f + good * 0.5f;

        return 1f / score ;
    }
}