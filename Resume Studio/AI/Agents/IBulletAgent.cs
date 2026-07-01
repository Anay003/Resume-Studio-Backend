namespace Resume_Studio.AI.Agents
{
    public interface IBulletAgent
    {
        Task<string> ImproveBulletAsync(string currentBullet);
    }
}
