public interface IDeepCoppy<T>
{
    /// <summary>
    /// allows to deep coppy data from 1 script to the other
    /// </summary>
    /// <param name="source"></param>
    public void CoppyDataFrom(T source);
}