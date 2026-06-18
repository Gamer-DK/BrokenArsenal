using System.Threading.Tasks;
using UnityEngine;
public class HealthSystem : MonoBehaviour, ITakeDamage
{
    public float Health { get; private set; } = 10;
    private float resistance;
    void Awake()
    {
        var character = GetComponent<Character>();
        Health = character.BaseHealt;
        resistance = character.Resistance;
    }
    public async Task TakeDamage(float damage)
    {
        Health -= damage * (resistance * (gameObject.GetComponent<Poisen>()?.ImuneSystemPercentageReduction ?? 1f));
    }
}