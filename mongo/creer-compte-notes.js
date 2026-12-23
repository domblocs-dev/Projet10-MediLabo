// Crée le compte du service notes, limité à la base MediLaboNotes (lecture et écriture).
// Exécuté une seule fois par l'image mongo, au premier démarrage sur un volume vide, avec
// le compte administrateur. Nom et mot de passe : variables d'environnement du service mongo.
db.getSiblingDB("MediLaboNotes").createUser({
  user: process.env.NOTES_UTILISATEUR,
  pwd: process.env.NOTES_MOT_DE_PASSE,
  roles: [{ role: "readWrite", db: "MediLaboNotes" }]
});
