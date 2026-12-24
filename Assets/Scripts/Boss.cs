using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    public Animator mimic;
    public Animator skeleton;
    public int mimicHealth = 100;
    public int skeletonHealth = 150;
    public bool mimicFacesRight = true;
    public bool skeletonFacesRight = true;
    public float transitionTime = 1.5f;
    public TextMeshProUGUI healthText;
    public Slider healthBar;

    private int health;

    public int Phase { get; private set; } = 1;
    public bool IsDead { get; private set; }
    public bool IsTransitioning { get; private set; }

    private Animator Current
    {
        get { return Phase == 1 ? mimic : skeleton; }
    }

    void Start()
    {
        mimic.gameObject.SetActive(true);
        skeleton.gameObject.SetActive(false);
        SetHealth(mimicHealth);
    }

    void SetHealth(int amount)
    {
        health = amount;
        healthBar.minValue = 0;
        healthBar.maxValue = amount;
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        healthText.text = "Phase " + Phase + ": " + health;
        healthBar.value = health;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || IsTransitioning)
        {
            return;
        }

        health = Mathf.Max(health - damage, 0);
        UpdateHealthUI();

        if (health > 0)
        {
            Current.SetTrigger("Hurt");
        }
        else if (Phase == 1)
        {
            StartCoroutine(StartPhaseTwo());
        }
        else
        {
            IsDead = true;
            Current.SetBool("Death", true);
        }
    }

    IEnumerator StartPhaseTwo()
    {
        IsTransitioning = true;
        mimic.SetBool("Death", true);

        yield return new WaitForSeconds(transitionTime);

        mimic.gameObject.SetActive(false);
        skeleton.gameObject.SetActive(true);
        Phase = 2;
        SetHealth(skeletonHealth);

        IsTransitioning = false;
    }

    public void PlayAttack()
    {
        Current.SetTrigger("Attack");
    }

    public void Face(float direction)
    {
        bool facesRight = Phase == 1 ? mimicFacesRight : skeletonFacesRight;
        Current.GetComponent<SpriteRenderer>().flipX = facesRight ? direction < 0f : direction > 0f;
    }
}