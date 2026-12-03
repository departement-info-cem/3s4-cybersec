# Corrige-moi (activité bonus — rencontre 3.8)

Une petite application web volontairement vulnérable à l'injection SQL. Le but
n'est pas de l'attaquer pour gagner des points, mais de **prouver ton
correctif** comme on te le demande au TP3 : l'exploit fonctionne *avant* ta
correction, et ne fonctionne *plus après*.

Tu as besoin de **Python 3** (déjà sur le poste Kali) et de **sqlmap**. Tu peux
tout faire depuis le poste Kali du laboratoire de la rencontre 2.9.

## 1. Lancer l'application

```bash
python3 serveur.py
```

Elle écoute sur `http://localhost:8000`. La page `/cours?code=INFO-101` répond
« Ce cours est offert » si le code existe, et « Rien » sinon. Un secret est caché
dans une table `Secret` qui n'apparaît nulle part dans l'interface.

## 2. Attaquer la version vulnérable

Dans un autre terminal, lance sqlmap contre l'application :

```bash
sqlmap -u "http://localhost:8000/cours?code=INFO-101" -p code --batch --dump -T Secret
```

sqlmap confirme l'injection et sort le contenu de la table `Secret`. **Note ce
qu'il affiche** : c'est la preuve que la faille est exploitable.

## 3. Corriger

Ouvre `serveur.py` et trouve la ligne marquée `TODO` dans la fonction
`cours_existe`. Remplace la requête concaténée par la **requête paramétrée**
donnée juste en dessous, en commentaire. Arrête l'application (`Ctrl+C`) et
relance-la.

## 4. Prouver que c'est corrigé

Relance exactement la même commande sqlmap :

```bash
sqlmap -u "http://localhost:8000/cours?code=INFO-101" -p code --batch --flush-session --dump -T Secret
```

Cette fois, sqlmap doit répondre que le paramètre **n'est plus injectable**
(« all tested parameters do not appear to be injectable »). Le `--flush-session`
est important : il force sqlmap à tout retester au lieu de réutiliser ce qu'il
avait trouvé avant.

Tu viens de faire la démarche exacte du TP3 : un exploit qui marche avant le
correctif et qui échoue après. C'est **ça**, valider une correction de sécurité.
