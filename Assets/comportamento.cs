using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class comportamento : MonoBehaviour
{
    public Rigidbody variavel;
 
    public TMP_Text textoVida;
    public  TMP_Text textoDinheiro;
    public AudioSource som; 
    public AudioClip sombom; 
    public AudioClip sommau;

    void Update()
    {
        variavel.AddForce(0, 0, 1);
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            variavel.AddForce(-5,0,0);
            }
         if (Keyboard.current.rightArrowKey.isPressed)
        {
            variavel.AddForce(5,0,0);
            } 
        
        // Se a bola cair da plataforma, reinicia o jogo
        if (transform.position.y < -5f)
        {
            FindAnyObjectByType<controlador>().reiniciar();
        }

    }
    private void OnCollisionEnter(Collision quem)
    {
        if (quem.gameObject.tag == "barreirasbater")
        {
            textoVida.text=(int.Parse(textoVida.text)-1).ToString();
            som.PlayOneShot (sommau);
       
        }
        
        // Se a vida for igual ou menor a 0, reinicia o jogo
        if (int.Parse(textoVida.text) <= 0)
        {
            FindAnyObjectByType<controlador>().reiniciar();
        }
       
    }
     private void OnTriggerEnter(Collider quem)
    {
        if (quem.gameObject.tag == "moedinhas")
        {
            textoDinheiro.text=(int.Parse(textoDinheiro.text)+10).ToString();
            som.PlayOneShot(sombom);
        }

        if (quem.gameObject.tag == "FIM")
        {
            FindAnyObjectByType<controlador>().passou();
        }
        
    }
}
