using System.Collections;
using UnityEngine;

public class OpponentAI : MonoBehaviour
{
    [Header("Movement")]
    public float movementSpeed = 1f;
    public float rotationSpeed = 10f;
    public CharacterController characterController;
    public Animator animator;

    [Header("Combat")]
    public float attackCooldown = 0.5f;
    public int attackDamages = 5;
    public string[] attackAnimations = { "Attack1Animation", "Attack2Animation", "Attack3Animation", "Attack4Animation" };
    private float lastAttackTime;
    public float dodgeDistance = 2f;
    public int attackCount = 0;
    public int randomNumber;
    public float attackRadius = 2f;
    public FightingController[] fightingController;
    public Transform[] players;
    public bool isTakingDamage;

    [Header("Effects and Sound")]
    public ParticleSystem attack1Effect;
    public ParticleSystem attack2Effect;
    public ParticleSystem attack3Effect;
    public ParticleSystem attack4Effect;
    
    [Header("Health")]
    public int maxHealth=100;
    public int currentHealth;
    public HealthBar healthBar;

    public AudioClip[] hitSounds;

    void Awake()
    {
        currentHealth=maxHealth;
        healthBar.GiveFullHealth(currentHealth);
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        createRandomNumber();
    }

    void Update()
    {
        if (attackCount == randomNumber)
        {
            attackCount = 0;
            createRandomNumber();
        }

        for (int i = 0; i < fightingController.Length; i++)
        {
            if (players[i] == null) continue;

            float distance = Vector2.Distance(
                new Vector2(transform.position.x, transform.position.z),
                new Vector2(players[i].position.x, players[i].position.z)
            );

            if (players[i].gameObject.activeSelf && distance <= attackRadius)
            {
                animator.SetBool("Walking", false);

                if (Time.time - lastAttackTime > attackCooldown && !isTakingDamage)
                {
                    int randomAttackIndex = Random.Range(0, attackAnimations.Length);
                    PerformAttack(randomAttackIndex);
                    fightingController[i].StartCoroutine(fightingController[i].PlayHitDamageAnimation(attackDamages));
                }
            }
            else if (players[i].gameObject.activeSelf)
            {
                Vector3 direction = (players[i].position - transform.position).normalized;
                characterController.Move(direction * movementSpeed * Time.deltaTime);

                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

                animator.SetBool("Walking", true);
            }
        }
    }

    void createRandomNumber()
    {
        randomNumber = Random.Range(1, 5);
    }

    void PerformDodgeFront()
    {
        animator.Play("DodgeFrontAnimation");
        Vector3 dodgeDirection = -transform.forward * dodgeDistance;
        characterController.SimpleMove(dodgeDirection);
    }

    void PerformAttack(int attackIndex)
    {
        animator.Play(attackAnimations[attackIndex]);
        lastAttackTime = Time.time;
        Debug.Log($"Opponent attacked with {attackAnimations[attackIndex]}, damage: {attackDamages}");
    }

     public IEnumerator PlayHitDamageAnimation(int takeDamage)
    {
        yield return new WaitForSeconds(0.5f);

        if(hitSounds!=null && hitSounds.Length>0){
            int randomIndex=Random.Range(0,hitSounds.Length);
            AudioSource.PlayClipAtPoint(hitSounds[randomIndex],transform.position);
        }
        currentHealth -= takeDamage;
        healthBar.SetHealth(currentHealth);
        if(currentHealth<=0){
            Die();
        }
        animator.Play("HitDamageAnimation");
    }
    void Die(){
        Debug.Log("Opponent Died");
    }

    public void Attack1Effect() => attack1Effect?.Play();
    public void Attack2Effect() => attack2Effect?.Play();
    public void Attack3Effect() => attack3Effect?.Play();
    public void Attack4Effect() => attack4Effect?.Play();
}
