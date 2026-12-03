"""Corrige-moi — petite appli web vulnérable (activité bonus, rencontre 3.8).

Elle vérifie si un code de cours existe (comme le défi « Injection à l'aveugle »)
et cache un secret dans une table « Secret ». Une seule ligne est vulnérable.

Ton travail :
  1. Lancer l'appli :            python3 serveur.py
  2. L'attaquer avec sqlmap      (voir README.md) -> sqlmap sort le secret
  3. Corriger la ligne marquée « TODO » ci-dessous avec une requête paramétrée
  4. Relancer l'appli et sqlmap  -> sqlmap ne trouve plus rien

La requête paramétrée correcte est donnée en commentaire sous la ligne TODO.
"""

import html
import sqlite3
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlsplit

SECRET = "CEM{correctif_a_valider}"


def ouvrir_bd():
    bd = sqlite3.connect(":memory:")
    bd.executescript(
        "CREATE TABLE Cours (code TEXT, titre TEXT);"
        "CREATE TABLE Secret (valeur TEXT);"
    )
    bd.executemany(
        "INSERT INTO Cours VALUES (?, ?)",
        [("INFO-101", "Introduction"), ("INFO-205", "Bases de données")],
    )
    bd.execute("INSERT INTO Secret VALUES (?)", (SECRET,))
    return bd


def cours_existe(bd, code):
    # ───────────────────────────── TODO ─────────────────────────────
    # VULNÉRABLE : le code de l'utilisateur est concaténé dans la requête.
    requete = "SELECT titre FROM Cours WHERE code = '" + code + "'"
    return bd.execute(requete).fetchone() is not None
    #
    # CORRECTIF (à mettre à la place des deux lignes ci-dessus) :
    #   requete = "SELECT titre FROM Cours WHERE code = ?"
    #   return bd.execute(requete, (code,)).fetchone() is not None
    # ─────────────────────────────────────────────────────────────────


PAGE_EXISTE = ("<!doctype html><html lang=fr><head><meta charset=utf-8>"
               "<title>Cours trouvé</title></head><body><h1>Cours trouvé</h1>"
               "<p>Ce cours est offert cette session.</p></body></html>")
PAGE_ABSENT = ("<!doctype html><html lang=fr><head><meta charset=utf-8>"
               "<title>Rien</title></head><body><h1>Rien</h1></body></html>")


def page_cours(code):
    bd = ouvrir_bd()
    try:
        existe = cours_existe(bd, code)
    except Exception:  # noqa: BLE001 — en aveugle, on ne divulgue aucune erreur
        existe = False
    finally:
        bd.close()
    return PAGE_EXISTE if existe else PAGE_ABSENT


class Reponse(BaseHTTPRequestHandler):
    def envoyer(self, code, corps):
        donnees = corps.encode()
        self.send_response(code)
        self.send_header("Content-Type", "text/html; charset=utf-8")
        self.send_header("Content-Length", str(len(donnees)))
        self.end_headers()
        self.wfile.write(donnees)

    def do_GET(self):
        adresse = urlsplit(self.path)
        if adresse.path == "/cours":
            code = parse_qs(adresse.query).get("code", [""])[0][:500]
            self.envoyer(200, page_cours(code))
        else:
            self.envoyer(200, "<p>Essaie <a href='/cours?code=INFO-101'>/cours?code=INFO-101</a></p>")

    def log_message(self, format, *args):  # noqa: A002 — signature imposée
        print("%s - %s" % (self.address_string(), format % args), flush=True)


if __name__ == "__main__":
    print("En écoute sur http://localhost:8000  (Ctrl+C pour arrêter)")
    ThreadingHTTPServer(("0.0.0.0", 8000), Reponse).serve_forever()
