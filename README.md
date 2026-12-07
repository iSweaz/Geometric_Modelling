# Modélisation Géométrique
Avant le début de votre cours, je pensais que nous devions réaliser le tp seul. En me basant sur les solutions existantes pour réaliser des faces dans Unity je suis partie sur la création d'un mesh avec un MeshFilter.

## Fonctionnement - TP1

Ma Scene view est configuré en mode Wireframe et le script s'exécute directement en mode éditeur. Depuis ce dernier j'ai accès à différents paramètres relancer le calcul du mesh. Cela me permet d'accéder à différents paramètres et de relancer automatiquement le calcul du mesh lorsqu'ils sont modifiés.

Pour l'utiliser, il suffit d'attacher le script à un GameObject vide (Empty GameObject). Le mesh sera alors directement généré et pourra être modifié depuis les paramètres exposés dans l'inspecteur.

```c#
    [Delayed] public int m = 16;
    [Delayed] public float height = 1f;
    [Delayed] public float radius = 1f;
    [Delayed] public float truncatedHeight = 0f;
```

### Remarque
J'ai utilisé l'IA pour les parties concernant la gestion de plusieurs couleurs, lorsque je travaillais encore sans le mode Wireframe.

C'est notamment pour cette raison que certaines parties du code contiennent des éléments superflus, qui ne sont plus vraiment pertinents dans le fonctionnement actuel. On retrouve par exemple ce morceau de code :
```c#
 // Un sous-mesh par triangle
        for (int i = 0; i < triangleCount; i++)
        {
            Mesh.SetTriangles(new int[]
            {
                triangles[i * 3],
                triangles[i * 3 + 1],
                triangles[i * 3 + 2]
            }, i);
        }
```

## Fonctionnement - TP2 

Le fonctionnement réside uniquement dans 2 scripts. 

```MB_Loader.cs``` est utilisé pour l'encapsulation et sert côté éditeur. 

Le second, ```MeshOff.cs```, est ici pour toute la logique.
À l'aide de la classe <span style="color:green">```StreamReader```</span> et <span style="color:green">```StreamWriter```</span> permettent la lecture et l'écriture de fichier. 

Je charge dans un premier temps le fichier,  <span style="color:purple">```CalculateMesh```</span>(string[] elements) ce qui me permet de récupérer les données et de les afficher en renvoyant un objet de type <span style="color:green">```Mesh```</span> au MeshFilter présent dans ```MB_Loader.cs```. 

### Mesh endommagé
Je n'ai pas fait en sorte de l'ajouter, au rendu de la scène. 
En revanche il est possible de le générer avec le boutton ```Generate damage mesh``` juste en dessous de la variable "fileName" dans l'inspecteur. Cela générera le fichier avec le même nom et le suffixe "edited_".  
Il suffit ensuite d'avoir un nouveau gameobject avec le script ```MB_Loader.cs``` et de mettre "edited_nomDuMesh.off" 