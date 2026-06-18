public interface IAttack:IFilter
{
    float Damage { get; }
    float AttackRange { get; }
    void Attack(Character target);   
}
public interface IFilter
{
    
}
