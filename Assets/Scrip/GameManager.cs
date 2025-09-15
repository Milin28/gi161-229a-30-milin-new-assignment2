using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        Chicken chicken = new Chicken("Dorori", 10, 10, 0);
        Cow cow = new Cow("Mori", 10, 10, 0);
        Debug.Log("***Welcome to Oasis Farm*****");
        Debug.Log($"{chicken.Name} and {cow.Name} are living in the farm");
        Debug.Log($"=== {chicken.Name} ===");
        chicken.GetStats();
        chicken.MakeSound();
        chicken.Feed("corn");
        chicken.GetStats();
        chicken.Sleep();
        chicken.GetStats();

        Debug.Log($"=== {cow.Name} ===");
        cow.GetStats();
        cow.Moo();
        cow.Feed("grass");
        cow.MakeSound();    
        cow.GetStats();
    
        Debug.Log("Goodbye~~~~~~~");
    }



}
