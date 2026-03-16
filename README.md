POKER 

Bienvenue sur cette petite application de poker que nous avions du realiser au cour du projet professionnalisant réalisé par moi même

Langage : C#
Framework : .Net Framework 10

Cette application est basique, elle conciste a afficher 5 cartes piochées au hasard, il y a possibilité de les changer 1 fois.
Enfin, il y a un systeme de score attaché au programme qui vous permet d'enregistrer vos parties précédentes et de les afficher.


Les fonctions du jeu: 

Premierement il y a une fonction qui permet d'obtenir les valeurs de 5 cartes différentes.
Ensuite, une fonction est présente pour éviter de piocher des doublons de cartes, si c'est le cas, la carte est immédiatement changée.
Une fonction pour vérifier le type de main obtenue (paire, brelan, etc...)
Une pour changer afficher les cartes du jeu après avoir obtenus les valeurs des cartes
Enfin, une pour pouvoir changer les cartes en main.

Les fonctions de l'enregistrement :

Tout d'abord, il y a une fonction qui permet de copier les valeurs des cartes (familles, et chiffres) et les met dans un fichier texte.
Il y a 2 fonctions qui servent au chiffrement et au déchiffrement des scores entrées dans le fichier score.txt, dans notre cas, le chiffrement est basique car il s'agit du chiffrement césar, qui consiste a afficher les chiffres et les lettres a un interval régulier des caractères entrées (ex : a -> c, y -> a, z -> b, etc...).
Une troisieme fonctionnalité est de pouvoir afficher les scores, pour cela, les lignes chiffrées sont obtenus depuis le fichier score.txt, sont déchiffrés et les valeurs sont ensuite affiché sous forme de cartes a jouer.


Pour utiliser cette application, vous aurez besoin de la version 2026 de visual studio, et d'ouvrir la solution présente.
