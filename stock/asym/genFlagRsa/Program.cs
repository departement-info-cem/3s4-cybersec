// Génère les fichiers du défi « La clé privée a fuité » (cours 3.6):
//   stock/cle-privee-fuite.pem    clé privée RSA 2048 bits (PEM / PKCS#8)
//   stock/encrypted-flag-rsa.txt  mots de passe chiffrés au format de JeanLouisEtFilsAsym (OAEP-SHA256)
// Usage, depuis ce dossier: dotnet run -- ../..
// Attention: chaque exécution génère une NOUVELLE clé (le flag, lui, ne change pas).
using System.Security.Cryptography;
using System.Text;
var outDir = args[0];
using var rsa = RSA.Create(2048);
File.WriteAllText(Path.Combine(outDir, "cle-privee-fuite.pem"), rsa.ExportPkcs8PrivateKeyPem() + "\n");
var lignes = new (string mdp, string site)[] {
  ("Hiver2026!", "quebec.ca"),
  ("CEM{la-cle-privee-ne-doit-jamais-fuiter}", "ctf.info.cegepmontpetit.ca"),
  ("Pat4t3sFr1t3s", "facebook.com"),
};
var sb = new StringBuilder();
foreach (var (mdp, site) in lignes)
  sb.Append(Convert.ToBase64String(rsa.Encrypt(Encoding.UTF8.GetBytes(mdp), RSAEncryptionPadding.OaepSHA256)) + " @ " + site + Environment.NewLine);
File.WriteAllText(Path.Combine(outDir, "encrypted-flag-rsa.txt"), sb.ToString());
// vérification
using var r2 = RSA.Create();
r2.ImportFromPem(File.ReadAllText(Path.Combine(outDir, "cle-privee-fuite.pem")));
foreach (var l in File.ReadAllLines(Path.Combine(outDir, "encrypted-flag-rsa.txt")))
  Console.WriteLine(Encoding.UTF8.GetString(r2.Decrypt(Convert.FromBase64String(l.Split(" @ ")[0]), RSAEncryptionPadding.OaepSHA256)));
