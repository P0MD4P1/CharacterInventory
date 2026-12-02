namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        int totalQuantities = 0;
        int totalValues = 0;
        int mostExpensiveItemIndex = 0;
        string[] itemNames = {"Longsword", "Revolver", "Heavy ammo", "Throwing knives" };
        int[] itemQuantities = {1, 1, 36, 25};
        int[] itemValues = {150, 100, 2, 5};
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemNames[i] + " - x" + itemQuantities[i] + " - " + itemValues[i] + "$");
            totalQuantities += itemQuantities[i];
            totalValues += (itemValues[i] * itemQuantities[i]);
            
            if (itemValues[i] > itemValues[mostExpensiveItemIndex])
                {
                mostExpensiveItemIndex = i;
                }
        }
        Console.WriteLine("\nNombre total d'éléments : " + totalQuantities.ToString());
        Console.WriteLine("Valeur totale de l'inventaire : " + totalValues.ToString());
        Console.WriteLine("L'objet le plus cher de l'inventaire est " + itemNames[mostExpensiveItemIndex]);
    }
}