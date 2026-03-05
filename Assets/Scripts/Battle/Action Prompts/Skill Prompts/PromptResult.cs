public class PromptResult
{
    // amount of perfect, good hits and misses
    public int perfect;  
    public int good;
    public int miss;

    public bool IsCompleteMiss()  // bool to detect a complete fail, in which case no damage is dealt
    {
        return perfect + good == 0;
    }

    public float GetDamageMultiplier()
    {
        int totalHits = perfect + good + miss;

        if (IsCompleteMiss())  // if missed completely, no damage is dealt
        { 
            return 0;
        }

        float score = perfect * 1f + good * 0.5f;

        return score / totalHits;
    }
}