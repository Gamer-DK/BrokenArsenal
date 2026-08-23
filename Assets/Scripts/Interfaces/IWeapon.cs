public interface IWeapon:IFilter
{
    float Damage { get; }
    float AttackRange { get; }
    public void Initionalize(ObjectResolver componentResolver);
    public float Attack();
}
public interface IFilter
{
    
}
