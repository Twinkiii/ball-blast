
using UnityEngine;
using UnityEngine.UI;

public class Turret : MonoBehaviour
{
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform shootPoint;
    public float fireRate;
    public int damage;
    public int projectileAmount;
    [SerializeField] private float projectileInterval;

    [SerializeField] private Button restart;
    [SerializeField] private Button nextevel;

    [Space(5)]
    [SerializeField] private LevelState state;


    public int Damage => damage;
    public int ProjectileAmount => projectileAmount;
    public float FireRate => fireRate;

    private float timer;



    private void Awake()
    {
        state.Passed.AddListener(Save);
        state.Defeat.AddListener(Save);
        restart.onClick.AddListener(Save);
        nextevel.onClick.AddListener(Save);
        Load();
    }

    private void OnDestroy()
    {
        state.Passed.RemoveListener(Save);
        state.Defeat.RemoveListener(Save);
        state.Passed.RemoveListener(Save);
        state.Defeat.RemoveListener(Save);
    }

    private void Update()
    {
        timer += Time.deltaTime;
    }

    private void SpawnProjectile()
    {
        float startPosX = shootPoint.position.x - projectileInterval * (projectileAmount - 1) * 0.5f;
        for(int i = 0; i < projectileAmount; i++)
        {
            Projectile projectile = Instantiate(projectilePrefab, new Vector3(startPosX + i * projectileInterval, shootPoint.position.y, shootPoint.position.z), transform.rotation);
            projectile.SetDamage(damage);
            projectile.name = "projectile" + i;
        }
        
    }

    public void Fire()
    {
        if(timer >= fireRate)
        {
            SpawnProjectile();

            timer = 0;
        }
    }

    private void Save()
    {
        PlayerPrefs.SetInt("Damage:Damage", damage);
        PlayerPrefs.SetInt("Projectile Amount:Projectile Amount", projectileAmount);
        PlayerPrefs.SetFloat("Fire Rate:Fire Rate", fireRate);
    }

    private void Load()
    {
        damage = PlayerPrefs.GetInt("Damage:Damage", damage);
        projectileAmount = PlayerPrefs.GetInt("Projectile Amount:Projectile Amount", projectileAmount);
        fireRate = PlayerPrefs.GetFloat("Fire Rate:Fire Rate", fireRate);
    }
}
