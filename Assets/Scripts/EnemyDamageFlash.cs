
using System.Collections;
using UnityEngine;

public class EnemyDamageFlash : MonoBehaviour
{
    [Header("Damage Flash")]
    public Color flashColor = Color.red;
    public float flashDuration = 0.1f;

    [Header("Burning Effect")]
    public Color[] burningColors =
    {
        Color.red,
        new Color(1f, 0.15f, 0f), // Orange
        new Color(1f, 0.35f, 0f), // Orange
        //Color.yellow
    };

    public float burningSpeed = 10f;

    private SpriteRenderer[] sprites;
    private Color[] originalColors;
    private Coroutine flashCoroutine;
    private Coroutine burningCoroutine;

    private bool isBurning = false;

    void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>(true);
        originalColors = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalColors[i] = sprites[i].color;
        }
    }

    public void FlashRed()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    public void SetBurning(bool burning)
    {
        isBurning = burning;

        if (burning)
        {
            if (burningCoroutine == null)
            {
                burningCoroutine = StartCoroutine(BurningRoutine());
            }
        }
        else
        {
            if (burningCoroutine != null)
            {
                StopCoroutine(burningCoroutine);
                burningCoroutine = null;
            }

            RestoreOriginalColors();
        }
    }

    IEnumerator BurningRoutine()
    {
        float timer = 0f;

        while (true)
        {
            timer += Time.deltaTime * burningSpeed;

            // Cycle between red, orange and yellow
            float cycle = Mathf.Repeat(timer, 2f);
            int colorIndex = Mathf.FloorToInt(cycle);
            float lerpValue = cycle - colorIndex;

            Color currentColor = Color.Lerp(
                burningColors[colorIndex],
                burningColors[(colorIndex + 1) % burningColors.Length],
                lerpValue
            );

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                {
                    Color color = currentColor;
                    color.a = sprites[i].color.a;
                    sprites[i].color = color;
                }
            }

            yield return null;
        }
    }

    IEnumerator FlashRoutine()
    {
        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite != null)
            {
                Color color = flashColor;
                color.a = sprite.color.a;
                sprite.color = color;
            }
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null)
            {
                Color color = isBurning
                    ? burningColors[0]
                    : originalColors[i];

                color.a = sprites[i].color.a;
                sprites[i].color = color;
            }
        }

        flashCoroutine = null;
    }

    void RestoreOriginalColors()
    {
        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null)
            {
                Color color = originalColors[i];
                color.a = sprites[i].color.a;
                sprites[i].color = color;
            }
        }
    }
}
